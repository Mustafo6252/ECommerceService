using System.Text.Json.Serialization;

namespace ECommerceService.Models;

public class Product
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
    public decimal Price { get; set; }
    
    [JsonIgnore]
    public List<OrderDetails> OrderDetails { get; set; }
}