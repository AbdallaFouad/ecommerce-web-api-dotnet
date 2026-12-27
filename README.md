# E-Commerce Web API

A .NET 10 Web API for an online store: products, baskets, and user accounts with JWT login.

**Built with:** ASP.NET Core, EF Core, SQL Server, Redis, ASP.NET Core Identity

## What you need

- .NET 10 SDK
- SQL Server on your PC
- Redis on its default port (needed for baskets; the products list works without it, but slowly)

## How to run it

1. Clone the project:

   ```
   git clone https://github.com/AbdallaFouad/ecommerce-web-api-dotnet.git
   cd ecommerce-web-api-dotnet
   ```

2. Set your own JWT secret key (at least 32 characters). It is not in the repo, and the app will not start without it:

   ```
   dotnet user-secrets set "JWT:SecretKey" "put-your-own-long-random-key-here" --project ECommerce.API
   ```

3. If your SQL Server is not `Server=.`, change the two connection strings in `ECommerce.API/appsettings.json`.

4. Run it:

   ```
   dotnet run --project ECommerce.API
   ```

5. Open http://localhost:5271/swagger

The databases, tables and sample products are created the first time you run it.
