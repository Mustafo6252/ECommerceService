using ECommerceService.Data;
using ECommerceService.Models;
using Microsoft.EntityFrameworkCore;

namespace ECommerceService.Services;

public class OrderService
{
    private readonly ApplicationDbContex applicationDbContex;

    public OrderService(ApplicationDbContex applicationDbContex)
    {
        this.applicationDbContex = applicationDbContex;
    }

    public async Task<Order> PlaceOrderAsync(Order order)
    {
        this.applicationDbContex.Entry(order).State = EntityState.Added;
        await this.applicationDbContex.SaveChangesAsync();
        return order;
    }

    public async Task<Order> CancelOrderAsync(Order order)
    {
        this.applicationDbContex.Entry(order).State = EntityState.Deleted;
        await this.applicationDbContex.SaveChangesAsync();
        return order;;
    }

    public async Task<Order> UpdateOrderAsync(Order order)
    {
        this.applicationDbContex.Entry(order).State = EntityState.Modified;
        await this.applicationDbContex.SaveChangesAsync();
        return order;
    }

    public async Task<List<Order>> GetOrdersAsync()
    {
        return await this.applicationDbContex.Orders.ToListAsync();
    }

    public async Task<Order> GetOrderByIdAsync(Guid orderId)
    {
        return await this.applicationDbContex.Orders.FirstOrDefaultAsync(o => o.Id == orderId);
    }
}