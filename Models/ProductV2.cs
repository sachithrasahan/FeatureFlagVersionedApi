using System.IO;

namespace FeatureFlagVersionedApi.Models
{
    public class ProductV2
    {
        public ProductInfo Product { get; set; } = new ProductInfo();
        public PriceInfo Price { get; set; } = new PriceInfo(); 
        public InventoryInfo Inventory { get; set; } = new InventoryInfo();
    }

    public class ProductInfo
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
    }

    public class PriceInfo
    {
        public decimal Amount { get; set; }
        public string Currency { get; set; } = string.Empty;
    }

    public class InventoryInfo
    {
        public int Quantity { get; set; }
        public string Location { get; set; } = string.Empty;
    }
}
