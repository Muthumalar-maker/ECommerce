# E-Commerce Order Management System

A full-stack E-Commerce Order Management System developed using ASP.NET Core Web API, Angular, and SQL Server. The application supports customer shopping operations and administrative management of products, categories, orders, and inventory.

## Technologies Used

### Backend

- C#
- ASP.NET Core Web API (.NET 10)
- Entity Framework Core
- SQL Server
- JWT Authentication
- BCrypt Password Hashing
- Swagger / OpenAPI
- xUnit and Moq

### Frontend

- Angular 21
- TypeScript
- HTML5 and CSS3
- Bootstrap 5
- Bootstrap Icons
- Angular Router
- Angular HTTP Client
- JWT Authentication
- Angular Route Guards
- HTTP Interceptors
- Vitest

## Main Features

### Customer Module

- Customer registration and login
- JWT-based authentication
- Product browsing
- Product search and filtering
- Shopping cart management
- Add products to cart
- Update product quantities
- Remove cart items
- View cart totals
- Checkout and order placement

### Admin Module

- Admin login and role-based authorization
- Admin dashboard
- Category management
- Product management
- Customer management
- Order management
- Order item management
- Inventory management
- Audit log viewing

## Backend Features

- RESTful API architecture
- Repository and service layer pattern
- DTO-based request and response handling
- Input validation
- Entity Framework Core database operations
- Database relationships and constraints
- Transaction handling during checkout
- Inventory tracking
- Exception handling
- JWT authentication and role-based authorization

## Frontend Features

The frontend is developed using Angular 21 with standalone components. It provides separate interfaces for customers and administrators.

### Customer Interface

- Registration and login pages
- Customer product shopping page
- Product listing and search
- Shopping cart page
- Cart quantity management
- Cart item removal
- Cart total calculation
- Checkout workflow

### Admin Interface

- Admin login
- Admin dashboard
- Sidebar and navigation layout
- Dashboard statistics
- Category management pages
- Product management pages
- Customer management pages
- Order management pages
- Order item management pages
- Audit log pages

### Frontend Architecture

- Standalone Angular components
- Angular routing and navigation
- Authentication service
- Token service for JWT handling
- HTTP interceptor for authorization headers
- Authentication and admin route guards
- API services for backend communication
- Bootstrap styling and Bootstrap Icons

## Database

**Database:** SQL Server

**Database Name:** ECommerceDB

Main database tables:

- Users
- Customers
- Categories
- Products
- Carts
- CartItems
- Orders
- OrderItems
- Payments
- Inventory
- AuditLogs

Entity Framework Core migrations are included in the project.

## Project Structure

### Backend Structure

```text
ECommerce.Api/
│
├── Controllers/
├── DTOs/
├── Data/
├── Interfaces/
├── Middleware/
├── Migrations/
├── Models/
├── Repositories/
├── Services/
├── Program.cs
├── ECommerce.Api.csproj
└── ECommerce.Api.slnx
```

### Frontend Structure

```text
ecommerce-ui/
│
├── public/
├── src/
│   ├── app/
│   │   ├── core/
│   │   │   ├── api/
│   │   │   ├── guards/
│   │   │   ├── interceptors/
│   │   │   └── services/
│   │   │
│   │   ├── auth/
│   │   ├── admin/
│   │   ├── shop/
│   │   ├── cart/
│   │   ├── app.routes.ts
│   │   └── app.config.ts
│   │
│   ├── styles.css
│   └── index.html
│
├── angular.json
├── package.json
└── tsconfig.json
```

## How to Run the Project

### Prerequisites

- .NET 10 SDK
- Node.js and npm
- Angular CLI
- SQL Server Express
- Visual Studio or Visual Studio Code

### 1. Configure the Backend

Open the backend project directory:

```powershell
cd ECommerce.Api
```

Configure the database connection string and JWT settings using .NET User Secrets. Do not commit passwords or JWT signing keys to GitHub.

Example:

```powershell
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "YOUR_SQL_SERVER_CONNECTION_STRING"
dotnet user-secrets set "Jwt:Key" "YOUR_NEW_SECRET_KEY"
```

### 2. Run the Backend

```powershell
dotnet restore
dotnet build
dotnet run --launch-profile http
```

Backend URL:

```text
http://localhost:5079
```

Swagger documentation:

```text
http://localhost:5079/swagger
```

### 3. Run the Frontend

Open another terminal and navigate to the frontend directory:

```powershell
cd ecommerce-ui
```

Install dependencies:

```powershell
npm install
```

Start the Angular development server:

```powershell
npm start
```

Frontend URL:

```text
http://localhost:4200
```

The Angular application communicates with the backend API at:

```text
http://localhost:5079/api
```

## Testing

### Backend Testing

Build the backend:

```powershell
dotnet build
```

Run backend unit tests:

```powershell
dotnet test
```

### Frontend Testing

Run these commands inside the `ecommerce-ui` directory.

Build the frontend:

```powershell
npm run build
```

Run frontend tests:

```powershell
npm test -- --watch=false
```

## API Modules

| Module         | Main Operations                   |
| -------------- | --------------------------------- |
| Authentication | Register and Login                |
| Categories     | CRUD operations                   |
| Products       | CRUD, Search                      |
| Customers      | Customer management               |
| Cart           | Add, Update, Remove               |
| Checkout       | Place orders                      |
| Orders         | Order management and cancellation |
| Order Items    | Order item management             |
| Inventory      | Stock and low-stock management    |
| Audit Logs     | Audit record management           |
| Admin          | Dashboard statistics              |

## Day 8 – Final Verification

- Verified database tables, relationships, keys, and constraints.
- Checked inventory and product stock consistency.
- Verified order totals and payment records.
- Successfully built the backend and test projects.
- Executed backend unit tests: 20 passed, 0 failed.
- Verified Categories and Products APIs using Swagger with HTTP 200 OK responses.
- Removed temporary JWT diagnostic logging.

## Future Improvements

- Complete end-to-end testing of customer and admin workflows.
- Improve responsive UI and user experience.
- Add further integration and edge-case tests.
- Enhance deployment and production configuration.


