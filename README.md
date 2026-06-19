# GraphQLTest

A .NET 8 Web API that demonstrates a **full CRUD GraphQL API** using **GraphQL.NET** for managing categories and menus. The API supports both queries and mutations, with JWT Bearer authentication protecting the endpoints. It includes the **GraphiQL** interactive IDE for exploring and testing queries directly in the browser.

Data is stored in-memory using static lists for `Category` and `Menu` models. Categories have a one-to-many relationship with menus. The schema exposes `RootQuery` (with `categoryQuery` and `menuQuery` sub-queries) and `RootMutation` (with `categoryMutation` and `menuMutation` for create, update, and delete operations). Input types (`CategoryInputType`, `MenuInputType`) define the mutation argument shapes.

## Technologies

- .NET 8
- C#
- GraphQL.NET 7.7.1
- GraphiQL 2.0.0
- JWT Bearer Authentication
- Swagger / OpenAPI

## Features

- GraphQL queries: categories list, category by ID, menus list, menu by ID
- GraphQL mutations: add/update/delete categories and menus
- JWT Bearer authentication on GraphQL endpoints
- GraphiQL interactive IDE at `/graphql`
- In-memory data storage

## How to Run

```bash
dotnet run --project GraphQLTest
```

Open `http://localhost:5000/graphql` in your browser to access the GraphiQL IDE. Include an `Authorization: Bearer <token>` header for authenticated requests.
