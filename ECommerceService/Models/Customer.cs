using System.Text.Json.Serialization;

namespace ECommerceService.Models;

public class Customer
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public string Email { get; set; }
    public DateTimeOffset RegisteredOn { get; set; }
    
    [JsonIgnore]
    public List<Order> Orders { get; set; }
}