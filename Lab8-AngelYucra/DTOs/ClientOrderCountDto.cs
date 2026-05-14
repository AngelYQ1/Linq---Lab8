namespace Lab8_AngelYucra.DTOs;

public class ClientOrderCountDto
{
    public int ClientId { get; set; }
    public string ClientName { get; set; } = null!;
    public int OrderCount { get; set; }
}
