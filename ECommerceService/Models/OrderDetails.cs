using System.Text.Json.Serialization;

namespace ECommerceService.Models;

public class OrderDetails
{
    public Guid Id { get; set; }
    public int  Quantity { get; set; }
    public decimal Price { get; set; }
    
    public Guid OrderId { get; set; }
    [JsonIgnore]
    public virtual Order Order { get; set; }
    
    public Guid ProductId {get; set; }
    [JsonIgnore]
    public virtual Product Product { get; set; }
}