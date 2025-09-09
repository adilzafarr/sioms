public class OrderWithItemsDto
{
    public int OrderId { get; set; }
    public int CustomerId { get; set; }
    public DateTime OrderDate { get; set; }
    public string Status { get; set; } = string.Empty;
    public int ProductId { get; set; }
    public int Quantity { get; set; }
    public int FulfilledBy { get; set; }
}
