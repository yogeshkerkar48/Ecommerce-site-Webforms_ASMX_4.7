using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Net;
using System.Text;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace Ecommerce.Web.Infrastructure.Asmx
{
    // Thrown when an ASMX call returns a non-2xx status. Carries the backend's
    // { message, errors } envelope when present, so pages can surface it.
    public class AsmxException : Exception
    {
        public int StatusCode { get; }
        public IReadOnlyList<string> Errors { get; }

        public AsmxException(int statusCode, string message, IReadOnlyList<string> errors)
            : base(message)
        {
            StatusCode = statusCode;
            Errors = errors ?? new string[0];
        }
    }

    // Thrown when the backend is unreachable (not running, wrong port, refused).
    public class AsmxUnavailableException : Exception
    {
        public AsmxUnavailableException(string message, Exception inner)
            : base(message, inner)
        {
        }
    }

    // Minimal server-side HTTP client for the ASMX JSON services
    // (Ecommerce-site-ASMX_Vue backend on port 51000). Mirrors what the Vue
    // frontend's src/api/client.js does: POST + JSON, unwrap the {"d": ...}
    // wrapper, and translate the { message, errors } error envelope into a
    // typed exception. Responses are PascalCase JSON of the same Core view
    // models this project already references, so T is usually a Core VM.
    public static class AsmxClient
    {
        public static string BaseUrl
        {
            get { return ConfigurationManager.AppSettings["asmx:BaseUrl"] ?? "http://localhost:51000/Asmx/"; }
        }

        // path is "<Service>.asmx/<Method>" relative to BaseUrl. body is
        // serialized as-is; anonymous objects with the method's parameter
        // names (camelCase keys, nulls included) work directly.
        public static T Post<T>(string path, object body, string bearerToken = null)
        {
            try
            {
                var request = BuildRequest(path, body, bearerToken);
                using (var response = (HttpWebResponse)request.GetResponse())
                {
                    return ReadSuccess<T>(response);
                }
            }
            catch (WebException ex)
            {
                throw TranslateFailure(ex, path);
            }
        }

        private static HttpWebRequest BuildRequest(string path, object body, string bearerToken)
        {
            var request = (HttpWebRequest)WebRequest.Create(BaseUrl.TrimEnd('/') + "/" + path);
            request.Method = "POST";
            request.ContentType = "application/json; charset=utf-8";
            request.Accept = "application/json";
            request.Timeout = 15000;
            request.ReadWriteTimeout = 15000;
            if (!string.IsNullOrEmpty(bearerToken))
            {
                request.Headers.Add(HttpRequestHeader.Authorization, "Bearer " + bearerToken);
            }

            var payload = Encoding.UTF8.GetBytes(JsonConvert.SerializeObject(body ?? new { }));
            request.ContentLength = payload.Length;
            using (var stream = request.GetRequestStream())
            {
                stream.Write(payload, 0, payload.Length);
            }
            return request;
        }

        private static T ReadSuccess<T>(HttpWebResponse response)
        {
            using (var reader = new StreamReader(response.GetResponseStream(), Encoding.UTF8))
            {
                var raw = reader.ReadToEnd();
                var wrapper = JObject.Parse(raw);
                var d = wrapper["d"];
                if (d == null || d.Type == JTokenType.Null)
                {
                    return default(T);
                }
                return d.ToObject<T>();
            }
        }

        private static Exception TranslateFailure(WebException ex, string path)
        {
            var response = ex.Response as HttpWebResponse;
            if (response == null)
            {
                var inner = ex.InnerException ?? ex;
                return new AsmxUnavailableException(
                    "The ASMX backend is not reachable at " + BaseUrl + " (" + inner.Message + ")", inner);
            }

            string message = null;
            var errors = new List<string>();
            try
            {
                using (var reader = new StreamReader(response.GetResponseStream(), Encoding.UTF8))
                {
                    var raw = reader.ReadToEnd();
                    var envelope = JObject.Parse(raw);
                    // Our Fail() writes lowercase {message, errors}; ASP.NET's
                    // own 500 handler writes {Message: ...}.
                    var messageToken = envelope["message"] ?? envelope["Message"];
                    if (messageToken != null)
                    {
                        message = messageToken.ToString();
                    }
                    var errorsToken = envelope["errors"];
                    if (errorsToken is JArray)
                    {
                        foreach (var item in (JArray)errorsToken)
                        {
                            errors.Add(item.ToString());
                        }
                    }
                }
            }
            catch (Exception)
            {
                // Non-JSON error body; fall through to the status description.
            }

            var status = (int)response.StatusCode;
            return new AsmxException(
                status,
                message ?? ("ASMX call failed: " + path + " -> " + status + " " + response.StatusDescription),
                errors);
        }
    }
}
