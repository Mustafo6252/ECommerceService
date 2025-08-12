using System.Text.Json.Serialization;

namespace ECommerceService.Models;

public class Order
{
    public Guid Id { get; set; }
    public DateTimeOffset OrderDate { get; set; }
    public decimal TotalAmount { get; set; }
    
    public Guid CustomerId { get; set; }
    [JsonIgnore]
    public virtual Customer Customer { get; set; }
    [JsonIgnore]
    public List<OrderDetails> OrderDetails { get; set; }
}