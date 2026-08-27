using System.Web;

namespace Ecommerce.Web.Infrastructure.Asmx
{
    // Server-side store for the JWT issued by AuthService.asmx/Login.
    // The Web Forms app keeps its cookie auth for pages; the bearer token
    // lives in Session so it never reaches the browser. Pages/controls call
    // GetToken() when invoking bearer-protected endpoints. Takes the same
    // HttpSessionStateBase wrapper the other session extensions use.
    public static class AsmxTokenStore
    {
        private const string TokenKey = "AsmxJwt";

        public static string GetToken(HttpSessionStateBase session)
        {
            return session[TokenKey] as string;
        }

        public static void SetToken(HttpSessionStateBase session, string token)
        {
            session[TokenKey] = token;
        }

        public static void Clear(HttpSessionStateBase session)
        {
            session.Remove(TokenKey);
        }
    }
}
