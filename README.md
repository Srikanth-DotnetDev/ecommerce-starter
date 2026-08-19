# Ecommerce Starter (.NET 10)

A simple ASP.NET Core MVC ecommerce application with:

- Customer login
- Product catalog browsing
- Add to cart
- Cart summary with totals

## Tech Stack

- .NET 10
- ASP.NET Core MVC
- Cookie Authentication
- Session-based in-memory cart

## Demo Credentials

- Username: `customer`
- Password: `Password@123`

## Run

```bash
dotnet run
```

Open the app URL shown in terminal, then login and start shopping.

## Main Endpoints

- `GET /Account/Login`
- `GET /Store/Index`
- `POST /Cart/Add`
- `GET /Cart/Summary`
- `POST /Cart/Remove`
