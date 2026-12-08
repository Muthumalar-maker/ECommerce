# Commerce Admin

Standalone Angular 21 admin frontend for the ECommerce .NET API.

## Run locally

Start the API from the repository root using its HTTP launch profile:

```powershell
dotnet run --launch-profile http
```

In another terminal, run the frontend from `ecommerce-ui`:

```powershell
npm install
npm start
```

Open `http://localhost:4200`. The frontend calls `http://localhost:5079/api`, which matches the API's HTTP launch profile and its configured Angular CORS origin.

## Build and tests

```powershell
npm run build
npm test -- --watch=false
```

The admin includes live dashboard statistics and management screens for categories, products, customers, orders, order items, and read-only audit logs. API operations and validation follow the existing backend controllers and models.
