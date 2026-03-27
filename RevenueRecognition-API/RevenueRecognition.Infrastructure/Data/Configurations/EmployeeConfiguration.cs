using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RevenueRecognition.Domain.Models;

namespace RevenueRecognition.Infrastructure.Data.Configurations;

public class EmployeeConfiguration : IEntityTypeConfiguration<Employee>
{
    public void Configure(EntityTypeBuilder<Employee> builder)
    {
        builder.HasKey(e => e.Id);
        builder.Property(e => e.Login).IsRequired().HasMaxLength(50);
        builder.Property(e => e.Password).IsRequired().HasMaxLength(100);
        builder.Property(e => e.Role).IsRequired().HasMaxLength(20);
        
    }
}