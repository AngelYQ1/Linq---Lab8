namespace Lab8_AngelYucra.DTOs;

public class OrderDetailListDto
{
    public int OrderId { get; set; }
    public string ProductName { get; set; } = null!;
    public int Quantity { get; set; }
}
