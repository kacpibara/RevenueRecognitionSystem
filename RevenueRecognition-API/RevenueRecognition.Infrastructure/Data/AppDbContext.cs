using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RevenueRecognition.Domain.Models;
namespace RevenueRecognition.Infrastructure.Data;
public class AppDbContext : DbContext
{

    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
        
    }
    
    public DbSet<Client> CLients { get; set; }
    public DbSet<IndividualClient> IndividualClients { get; set; }
    public DbSet<CompanyClient> CompanyClients  { get; set; }
    public DbSet<Employee> Employees { get; set; }
    public DbSet<Software> Softwares { get; set; }
    public DbSet<Discount> Discounts { get; set; }
    public DbSet<Payment> Payments { get; set; }
    public DbSet<Contract> Contracts { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
        
        modelBuilder.Entity<Contract>()
            .Property(c => c.FinalPrice)
            .HasColumnType("decimal(18,2)");
        
        modelBuilder.Entity<Discount>()
            .Property(d => d.Value)
            .HasColumnType("decimal(18,2)");
        
        modelBuilder.Entity<Employee>().HasData(new 
        { 
            Id = 1, 
            Login = "admin1", 
            Password = "admin123", 
            Role = "Admin" 
        });
        
        modelBuilder.Entity<Software>().HasData(
            new { Id = 1, Name = "System Księgowy Pro", Description = "Pełna księgowość", Version = "2024.1", Category = "Finanse", YearlyPrice = 2000m },
            new { Id = 2, Name = "Magazynier X", Description = "Zarządzanie zapasami", Version = "1.0", Category = "Logistyka", YearlyPrice = 1500m }
        );
        
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
    }
    
}