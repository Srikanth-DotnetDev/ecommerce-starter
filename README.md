# Ecommerce Starter

A small online store built with ASP.NET Core MVC on .NET 10. Customers sign in, browse products, fill a cart and see their total.

![CI](https://github.com/Srikanth-DotnetDev/ecommerce-starter/actions/workflows/ci.yml/badge.svg)

## What it shows

- Cookie authentication, with the store and cart open only to signed-in users
- A session cart that merges repeat items and tracks quantities
- Anti-forgery tokens on every form post
- Services kept separate from controllers through dependency injection

## Run it

You need the .NET 10 SDK.

```bash
dotnet run
```

Sign in with the demo account: `customer` / `Password@123`.

## Current limits

This is a learning project. The demo account and product list are hard-coded, carts live in memory, and there is no checkout. Real use would need ASP.NET Core Identity and a database.
