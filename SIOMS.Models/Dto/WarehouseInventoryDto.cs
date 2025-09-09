namespace SIOMS.Models
{
    public class WarehouseInventoryDto
    {
        public int WarehouseId { get; set; }
        public string WarehouseName { get; set; } = string.Empty;
        public int ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public string ProductSku { get; set; } = string.Empty;
        public decimal ProductPrice { get; set; }
        public int ReorderLevel { get; set; }
        public int CurrentStock { get; set; }
        public bool IsLowStock => CurrentStock <= ReorderLevel;
        public decimal TotalValue => CurrentStock * ProductPrice;
    }
}