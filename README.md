# FeatureFlagVersionedApi

Small ASP.NET Core API demonstrating API versioning and feature flags.

## Prerequisites

- .NET 10 SDK installed.
- An IDE such as Visual Studio (recommended) or VS Code.
- Optional: `curl` or an HTTP client extension (e.g., REST Client).

## Required NuGet packages

From the project folder, add the following if they are not already present:

````````

## Restore, build and run (CLI)

From the repository root:

````````
Or open the solution in Visual Studio and use the __Build__ and __Run__ commands (F5 / Ctrl+F5).

The app will listen on the URLs configured in `Properties/launchSettings.json` (or the URL printed by `dotnet run`).

## Configuration (appsettings.json)

The application uses the .NET Feature Management section named `FeatureManagement`. Define the feature flags there using the exact keys declared in `FeatureFlags\FeatureFlags.cs`.

Example `appsettings.json` snippet:
```json
{
  "FeatureManagement": {
    "UseV1ProductApi": true,
    "UseV2ProductApi": true
  }
}

````````

- Set a flag to `true` to enable that version's endpoints.

## Endpoints

- GET `/api/1/products` — v1 products endpoint (feature: `UseV1ProductApi`)
- GET `/api/2/products` — v2 products endpoint (feature: `UseV2ProductApi`)


## Exact response structures (derived from the code)

- v1 (returns an object with `version` and `products`, each product is `ProductV1` with `id`, `name`, `price`):

```json
{
  "version": "v1",
  "products": [
    {
      "id": 1,
      "name": "Apple",
      "price": 1.2
    },
    {
      "id": 2,
      "name": "Banana",
      "price": 0.8
    },
    {
      "id": 3,
      "name": "Carrot",
      "price": 0.5
    }
  ]
}
```

- v2 (returns an object with `version` and `products`, each product is `ProductV2` with `product`, `price`, and `inventory` nested objects):

```json
{
  "version": "v2",
  "products": [
    {
      "product": {
        "id": 1,
        "name": "Apple"
      },
      "price": {
        "amount": 1.2,
        "currency": "USD"
      },
      "inventory": {
        "quantity": 100,
        "location": "Warehouse A"
      }
    },
    {
      "product": {
        "id": 2,
        "name": "Banana"
      },
      "price": {
        "amount": 0.8,
        "currency": "USD"
      },
      "inventory": {
        "quantity": 200,
        "location": "Warehouse B"
      }
    }
  ]
}
```

## Swagger / API explorer

If `Swashbuckle.AspNetCore` and `Asp.Versioning.ApiExplorer` are installed, the app exposes Swagger in Development. Open `/swagger` in the browser when running under the Development environment.

## Notes and troubleshooting

- Ensure the `FeatureManagement` keys in `appsettings.json` exactly match the constants in `FeatureFlags`.
- If you see missing extension method errors (e.g., `AddVersionedApiExplorer` or `UseSwaggerUI`), confirm the NuGet packages listed above are installed and add `using` imports in `Program.cs`:
  - `using Asp.Versioning.ApiExplorer;`
  - `using Microsoft.OpenApi.Models;`
- Example HTTP requests are provided in `FeatureFlagVersionedApi.http`.
