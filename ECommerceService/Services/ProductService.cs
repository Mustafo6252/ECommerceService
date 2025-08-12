using ECommerceService.Data;
using ECommerceService.Models;
using Microsoft.EntityFrameworkCore;

namespace ECommerceService.Services;

public class ProductService
{
    private readonly ApplicationDbContex applicationDbContex;

    public ProductService(ApplicationDbContex applicationDbContex)
    {
        this.applicationDbContex = applicationDbContex;
    }

    public async Task<Product> AddProductAsync(Product product)
    {
        this.applicationDbContex.Entry(product).State = EntityState.Added;
        await this.applicationDbContex.SaveChangesAsync();
        return product;
    }

    public async Task<Product> UpdateProductAsync(Product product)
    {
        this.applicationDbContex.Entry(product).State = EntityState.Modified;
        await this.applicationDbContex.SaveChangesAsync();
        return product;
    }

    public async Task<Product> DeleteProductAsync(Product product)
    {
        this.applicationDbContex.Entry(product).State = EntityState.Deleted;
        await this.applicationDbContex.SaveChangesAsync();
        return product;
    }

    public async Task<List<Product>> GetProductsAsync()
    {
        return await this.applicationDbContex.Products.ToListAsync();
    }

    public async Task<Product> GetProductsByIdAsync(Guid Id)
    {
        var product =await this.applicationDbContex.Products.FirstOrDefaultAsync(p => p.Id == Id);
        return product;
    }
}