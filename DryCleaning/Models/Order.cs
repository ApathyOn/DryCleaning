
namespace DryCleaning.Models;

public class Order
{
    public int Id { get; set; }

    public string OwnerName { get; set; } = string.Empty;

    public string ItemDescription { get; set; } = string.Empty;

    public string ServiceType { get; set; } = string.Empty;

    public DateTime AcceptanceDate { get; set; }

    public decimal Cost { get; set; }
}
