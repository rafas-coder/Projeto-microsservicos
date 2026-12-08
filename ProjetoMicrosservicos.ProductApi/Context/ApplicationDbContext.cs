using Microsoft.EntityFrameworkCore;
using ProjetoMicrosservicos.ProductApi.Models;

namespace ProjetoMicrosservicos.ProductApi.Context;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) 
        : base(options) { }

    public DbSet<Category> Categories { get; set; }
    public DbSet<Product> Products { get; set; }
}
