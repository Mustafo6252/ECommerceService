using ECommerceService.Data;
using ECommerceService.Models;
using Microsoft.EntityFrameworkCore;

namespace ECommerceService.Services;

public class CustomerService
{
    private readonly ApplicationDbContex applicationDbContex;

    public CustomerService(ApplicationDbContex applicationDbContex)
    {
        this.applicationDbContex = applicationDbContex;
    }

    public async Task<Customer> AddCustomerAsync(Customer customer)
    {
        this.applicationDbContex.Entry(customer).State = EntityState.Added;
        await this.applicationDbContex.SaveChangesAsync();
        return customer;
    }

    public async Task<Customer> UpdateCustomerAsync(Customer customer)
    {
        this.applicationDbContex.Entry(customer).State = EntityState.Modified;
        await this.applicationDbContex.SaveChangesAsync();
        return customer;
    }

    public async Task<Customer> DeleteCustomerAsync(Customer customer)
    {
        this.applicationDbContex.Entry(customer).State = EntityState.Deleted;
        await this.applicationDbContex.SaveChangesAsync();
        return customer;
    }

    public async Task<List<Customer>> GetCustomersAsync()
    {
        return await this.applicationDbContex.Customers.ToListAsync();
    }

    public async Task<Customer> GetCustomerByIdAsync(Guid customerId)
    {
        return await this.applicationDbContex.Customers.FirstOrDefaultAsync(c => c.Id == customerId);
    }
}