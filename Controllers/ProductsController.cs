using Asp.Versioning;
using FeatureFlagVersionedApi.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.FeatureManagement;
using Microsoft.FeatureManagement.Mvc;

namespace FeatureFlagVersionedApi.Controllers
{
    [ApiVersion("2")]
    [ApiVersion("1")]
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        private readonly IFeatureManager _featureManager;

        public ProductsController(IFeatureManager featureManager)
        {
            _featureManager = featureManager;
        }

        // v1 endpoint
        [HttpGet]
        [MapToApiVersion("1")]
        public async Task<IActionResult> GetV1()
        {
            if (!await _featureManager.IsEnabledAsync(FeatureFlags.UseV1ProductApi))
            {
                return NotFound("The v1 Product API is not available.");
            }

            var products = new[]
            {
                new ProductV1 { Id = 1, Name = "Apple", Price = 1.2M },
                new ProductV1 { Id = 2, Name = "Banana", Price = 0.8M },
                new ProductV1 { Id = 3, Name = "Carrot", Price = 0.5M }
            };

            return Ok(new { Version = $"v1", Products = products });
        }

        // v2 endpoint
        [HttpGet]
        [MapToApiVersion("2")]
        public async Task<IActionResult> GetV2()
        {
            if (!await _featureManager.IsEnabledAsync(FeatureFlags.UseV2ProductApi))
            {
                return NotFound("The v2 Product API is not available.");
            }

            var products = new[]
                {
                new ProductV2
                {
                    Product = new ProductInfo { Id = 1, Name = "Apple" },
                    Price = new PriceInfo { Amount = 1.2M, Currency = "USD" },
                    Inventory = new InventoryInfo { Quantity = 100, Location = "Warehouse A" }
                },
                new ProductV2
                {
                    Product = new ProductInfo { Id = 2, Name = "Banana" },
                    Price = new PriceInfo { Amount = 0.8M, Currency = "USD" },
                    Inventory = new InventoryInfo { Quantity = 200, Location = "Warehouse B" }
                }
            };

            return Ok(new { Version = "v2", Products = products });
        }
    }
}