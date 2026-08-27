# Legacy eCommerce — ASP.NET Web Forms

A small eCommerce web application (product catalog, cart, checkout, accounts) built on
**.NET Framework 4.7** with **ASP.NET Web Forms**.

> **Architecture change — ASMX backend integration:** this app no longer reads the
> catalog/cart/checkout database directly. All product, cart, pricing, checkout, and
> order-history data is fetched **server-side** from the JSON ASMX services of the
> sibling app `Ecommerce-site-ASMX_Vue` (backend on `http://localhost:51000`).
> The local `Ecommerce.Services` / `Ecommerce.Data` projects were removed from the
> solution. Cookie-based ASP.NET Identity (login/registration pages) remains local
> against the shared `LegacyEcommerceDb`; login additionally fetches a JWT that is
> kept in session (never sent to the browser) for bearer-protected ASMX calls
> (PlaceOrder, GetHistory).

## Tech stack

- **.NET Framework 4.7**, C#
- **ASP.NET Web Forms** — master page, `.aspx` pages, user controls (`.ascx`), UpdatePanel (AJAX)
- **ASMX JSON services client** — `Infrastructure/Asmx/` (`HttpWebRequest` + Newtonsoft.Json,
  unwraps the `{"d":...}` envelope, typed wrappers returning the shared `Ecommerce.Core` view-models)
- **ASP.NET Identity + OWIN** — authentication (cookie-based)
- **Unity** — DI (container kept for `BuildUp`; no local data services registered anymore)
- **SQL Server Express** — Identity store only (`DefaultConnection`)
- **Bootstrap 3 + jQuery** — styling & DataTables

## Architecture

```
Browser
  │  .aspx pages only
  ▼
Ecommerce.Web (Web Forms UI, port 52000)      Ecommerce.Core
  │  Infrastructure/Asmx: server-side JSON      (view-models & models —
  │  POST + Bearer JWT, "d"-unwrap              shared shapes with the
  ▼                                               ASMX backend)
ASMX backend (Ecommerce-site-ASMX_Vue, port 51000)
  └─► SQL Server LegacyEcommerceDb
```

- Data flow: **page → `AsmxApi`/`AsmxCart` → ASMX backend → database**. The page
  never touches the database.
- The backend is a **hard dependency** — no local data fallbacks. If port 51000 is
  down, data pages error out (by design).

## Prerequisites

- Windows with **Visual Studio 2022** (or MSBuild) and the **.NET Framework 4.7** targeting pack
- **SQL Server Express** running on `.\SQLEXPRESS` (Mixed Mode auth; SQL login `legacy_app_user`)
- The **ASMX backend repo** (`Ecommerce-site-ASMX_Vue`) checked out beside this repo —
  its `Ecommerce.Web` must be running on **port 51000** before browsing this app
- IIS Express (bundled with Visual Studio)

## Database setup (one time)

Identity tables only (catalog/order tables belong to the backend repo's scripts, and
both apps share one database):

```powershell
sqlcmd -S .\SQLEXPRESS -E -i "database\01_create_database.sql"
sqlcmd -S .\SQLEXPRESS -E -i "database\02_create_tables.sql"
sqlcmd -S .\SQLEXPRESS -E -i "database\03_seed_data.sql"
sqlcmd -S .\SQLEXPRESS -E -i "database\04_create_identity_tables.sql"
```

If Identity was ever recreated by an ASP.NET **Core** app (symptom: login/register 500,
`Invalid column name 'LockoutEndDateUtc'` / `NormalizedUserName` errors), drop the
leftover Core tables (`AspNetUserTokens`, `AspNetRoleClaims`, `AspNetUserClaims` of Core
shape) and rerun script `04`.

Verify: `SELECT * FROM Product;` returns 6 rows.

## Running the app

### 1. Start the ASMX backend first

Open `Ecommerce-site-ASMX_Vue/backend/src/LegacyEcommerce/LegacyEcommerce.sln`,
set `Ecommerce.Web` as startup, **Ctrl+F5** → runs at http://localhost:51000/.

Sanity check: POST `http://localhost:51000/Asmx/HealthService.asmx/Ping` with
JSON body `{}` → `{"d":{"status":"ok",...}}`

### 2. Then this Web Forms app

**Option A — Visual Studio**

1. Open `src/LegacyEcommerce/LegacyEcommerce.sln` (two projects: `Ecommerce.Core`, `Ecommerce.Web`).
2. Set **Ecommerce.Web** as the startup project.
3. Press **F5** (debug) or **Ctrl+F5** (run). NuGet packages restore automatically on build.

**Option B — IIS Express (command line)**

```powershell
& "C:\Program Files\IIS Express\iisexpress.exe" /path:"src\LegacyEcommerce\Ecommerce.Web" /port:52000
```

Then browse to <http://localhost:52000/>.

> **Note:** NuGet `packages/` are not committed (see `.gitignore`); they restore on build
> or via `nuget restore`.

## Configuration

`src/LegacyEcommerce/Ecommerce.Web/Web.config`:

- `asmx:BaseUrl` — base URL of the ASMX services (default `http://localhost:51000/Asmx/`).
  Must match the backend port; also used for cart/checkout/orders calls.
- `DefaultConnection` — SQL connection for ASP.NET Identity (shared `LegacyEcommerceDb`).
  The former EF/EDMX connection string was removed with the local data layer.

## Project structure

```
Ecommerce-site-Webforms/
├─ database/                     SQL scripts (create DB, tables, seed, identity)
├─ docs/                         Migration plan, guides (local only — gitignored)
├─ src/LegacyEcommerce/
│  ├─ Ecommerce.Web/             ASP.NET Web Forms UI
│  │  ├─ Infrastructure/Asmx/    ASMX client: AsmxClient (HTTP + "d"-unwrap +
│  │  │                          error envelope), AsmxApi (typed endpoint wrappers),
│  │  │                          AsmxCart (cart policy), AsmxTokenStore (session JWT)
│  │  ├─ Site.Master             shared layout (navbar, sidebar, mini-cart, ScriptManager)
│  │  ├─ Default / Products / ProductDetail / Cart .aspx
│  │  ├─ Account/                Login, Register, Orders
│  │  ├─ Checkout/               Address → Shipping → Payment → Confirmation
│  │  ├─ Controls/               Sidebar, MiniCart, ProductList, CartTable (.ascx)
│  │  └─ App_Start/              UnityConfig (empty container), IdentityConfig, Startup.Auth
│  └─ Ecommerce.Core/            shared models, view-models, interfaces
└─ LegacyEcommerce.sln           (Core + Web only)
```

## How the ASMX integration works

- All calls are `POST` with `Content-Type: application/json`; the method name is
  appended to the service URL (`ProductsService.asmx/GetList`). Responses arrive
  wrapped as `{"d": ...}` in PascalCase — `AsmxClient` unwraps and deserializes
  into the shared Core view-models.
- **Server-authoritative pricing:** the session cart stores only
  `{ProductId, Quantity}` display state; every render re-prices via
  `CartService.asmx/Price`, and `CheckoutService.asmx/PlaceOrder` re-prices and
  re-validates before persisting. Client-supplied prices are never trusted.
- **Auth bridge:** pages are guarded by the Identity cookie (`<location>` rules in
  `Web.config`); bearer-protected endpoints use a JWT fetched at login
  (`AuthService.asmx/Login`, same credentials, shared Identity DB) and stored in
  session via `AsmxTokenStore`. A 401 clears the token and redirects to Login with
  a ReturnUrl.
- **Known limitations (by design):** mock payment; orders persist header only
  (no line items); no stock validation. These live in the backend — do not "fix"
  them here.

## Testing that Web Forms really calls the backend

1. Watch the backend log while clicking around this app:
   `Ecommerce-site-ASMX_Vue/backend/src/LegacyEcommerce/Ecommerce.Web/logs/api-yyyyMMdd.log`
   (or the VS **Output** window when the backend runs under F5) — every page load
   produces `POST /Asmx/ProductsService.asmx/GetList`, `CartService.asmx/Price`, etc.
2. Kill/stop the backend (port 51000) and refresh — data pages fail; restart it and
   they work again. Proof of the hard dependency.
3. VS cross-solution debugging: breakpoint `ProductsService.asmx.cs → GetList` in the
   backend solution, load `Products.aspx` here — the breakpoint fires.

## Notes on the MVC → Web Forms migration

- Controllers → `.aspx` pages + code-behind; Razor views → Web Forms markup + user controls.
- `_Layout.cshtml` → `Site.Master`; partials/child-actions → `.ascx` controls.
- MVC AJAX (jQuery) → `UpdatePanel`; `[Authorize]` → `Web.config` `<location>` rules;
  anti-forgery token → `ViewStateUserKey`.
- Later, the in-process service/data layers were replaced by the ASMX backend calls
  described above (the `Core`/`Services`/`Data` split lives on unchanged in the
  ASMX_Vue backend repo).

See the `docs/` folder (local only) for the full migration plan, a beginner guide, an
MVC-vs-Web Forms comparison, and a parity checklist.
