
using ECommerceService.Models;
using Microsoft.EntityFrameworkCore;

namespace ECommerceService.Data;

public class ApplicationDbContex : DbContext
{
    public ApplicationDbContex(DbContextOptions<ApplicationDbContex> options): base(options)
    { }
    
    public DbSet<Customer> Customers { get; set; }
    public DbSet<Product> Products { get; set; }
    public DbSet<Order> Orders { get; set; }
    public DbSet<OrderDetails> OrderDetails { get; set; }

    override protected void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.Entity<Order>(builder =>
        {
            builder.HasKey(order => order.CustomerId);

            builder.HasOne(order => order.Customer)
                .WithMany(customer => customer.Orders)
                .HasForeignKey(order => order.CustomerId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<OrderDetails>(builder =>
        {
            builder.HasKey(orderDetails => new
                { orderDetails.OrderId, orderDetails.ProductId });

            builder.HasOne(orderDetails => orderDetails.Order)
                .WithMany(order => order.OrderDetails)
                .HasForeignKey(orderDetails => orderDetails.OrderId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(orderDetails => orderDetails.Product)
                .WithMany(product => product.OrderDetails)
                .HasForeignKey(orderDetails => orderDetails.ProductId)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }

    override protected void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        base.OnConfiguring(optionsBuilder);
    }
}