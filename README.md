# Turath — Full-Stack Handwoven Egyptian Rugs Storefront (Sections 5–12)

**Turath** is a full-stack e-commerce web application for handmade Egyptian kilims, wool carpets, prayer rugs, runners, and flatweaves crafted by vetted artisans across Siwa, Kerdasa, Akhmim, Fowa, and Aswan.

Built with **ASP.NET Core (.NET 10/11)**, **SQLite** (prepared statements & transactions), **BCrypt** password hashing, and a modular **Vanilla ES6 + CSS Design Tokens** storefront.

---

## Project Structure

```text
turath-storefront/
├── Turath.csproj             # ASP.NET Core project (Microsoft.Data.Sqlite + BCrypt.Net-Next)
├── Program.cs                # Kestrel host, security headers, global error handler, static files
├── .env.example              # Environment configuration template (copy to .env; never commit .env)
├── database/
│   ├── schema.sql            # Relational SQLite schema (18 tables + constraints + indexes)
│   └── seed.sql              # Coupon seed script (catalog & users seeded cleanly by DbInitializer)
├── Data/                     # DbService (parameterized SQLite) & DbInitializer
├── Services/                 # AppConfig (.env loader) & SecurityService (BCrypt, CSRF, HMAC, Image checks)
├── Endpoints/                # Auth, Account, Catalog, Cart/Orders/Payments, Admin APIs
├── wwwroot/                  # Frontend SPA (index.html, css/, js/, data/, uploads/, robots.txt, sitemap.xml)
├── docs/                     # Reports for Sections 10, 11, and 12 (Security, Test Plan, Bug Log, Manual, etc.)
└── tests/
    └── run-api-tests.ps1     # Automated end-to-end API, transaction & security test suite
```

---

## How to Run Locally

1. **Prerequisites:** [.NET SDK 10 or 11](https://dotnet.microsoft.com/)
2. **Configure Environment:**
   ```powershell
   cd turath-storefront
   copy .env.example .env
   ```
3. **Run the Server:**
   ```powershell
   dotnet restore
   .\start-turath.ps1
   ```
   *(Or `dotnet build --no-restore` followed by `dotnet exec .\bin\Debug\net10.0\Turath.dll`, which works even when Windows Application Control blocks unsigned `.exe` launchers.)*
4. Open **`http://localhost:8080/`** in your browser.
   *(For local HTTPS: run `dotnet dev-certs https --trust`, set `ENABLE_HTTPS_REDIRECT=true` and `COOKIE_SECURE=true` in `.env`, then open `https://localhost:8443/`.)*

### Seeded Demo Accounts
- **Admin:** `admin@turath.eg` / `Admin@Turath2026!`
- **Customer:** `demo@turath.eg` / `Turath@2026`
- **Coupons:** `TURATH10` (10% off min EGP 1,000), `WELCOME200` (EGP 200 off min EGP 1,500)
- **Sandbox Test Cards:** `4242 4242 4242 4242` (Approve), `4000 0000 0000 0002` (Decline)
- **Sample Trackable Orders:** `TR-2026-1042`, `TR-2026-1018`, `TR-2026-1055`

---

## Running Automated API & Security Tests
While the server is running on `http://localhost:8080`:
```powershell
powershell -ExecutionPolicy Bypass -File .\tests\run-api-tests.ps1
```
