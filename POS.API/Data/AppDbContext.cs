using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using POS.API;
using POS.Models;

namespace POS.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options, IHttpContextAccessor httpContextAccessor)
        : base(options)
    {
        CurrentBusinessId = BusinessAccess.GetBusinessId(httpContextAccessor.HttpContext?.User);
    }

    public int CurrentBusinessId { get; }

    public DbSet<Business> Businesses { get; set; }

    public DbSet<Category> Categories { get; set; }

    public DbSet<Product> Products { get; set; }

    public DbSet<Sale> Sales { get; set; }

    public DbSet<SaleDetail> SaleDetails { get; set; }

    public DbSet<User> Users { get; set; }

    public DbSet<Role> Roles { get; set; }

    public DbSet<UserRole> UserRoles { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Business>(entity =>
        {
            entity.ToTable("Business");
            entity.Property(business => business.Name).HasMaxLength(150).IsRequired();
            entity.Property(business => business.Address).HasMaxLength(250).IsRequired();
            entity.Property(business => business.PhoneNumber).HasMaxLength(32).IsRequired();
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.ToTable("Users");
            entity.HasKey(user => user.Id);
            entity.HasOne(user => user.Business).WithMany().HasForeignKey(user => user.BusinessId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.Property(user => user.Email).HasMaxLength(254).IsRequired();
            entity.Property(user => user.NormalizedEmail).HasMaxLength(254).IsRequired();
            entity.HasIndex(user => user.NormalizedEmail).IsUnique();
            entity.Property(user => user.PasswordHash).HasMaxLength(500).IsRequired();
            entity.Property(user => user.RefreshTokenHash).HasMaxLength(64);
        });

        modelBuilder.Entity<Role>(entity =>
        {
            entity.ToTable("Roles");
            entity.HasKey(role => role.Id);
            entity.Property(role => role.Name).HasMaxLength(50).IsRequired();
            entity.HasIndex(role => role.Name).IsUnique();
        });

        modelBuilder.Entity<UserRole>(entity =>
        {
            entity.ToTable("UserRoles");
            entity.HasKey(userRole => userRole.UserId);
            entity.HasOne(userRole => userRole.User)
                .WithOne(user => user.UserRole)
                .HasForeignKey<UserRole>(userRole => userRole.UserId);
            entity.HasOne(userRole => userRole.Role)
                .WithMany(role => role.UserRoles)
                .HasForeignKey(userRole => userRole.RoleId);
        });

        modelBuilder.Entity<Category>(entity =>
        {
            entity.HasKey(e => e.CatId);
            entity.HasQueryFilter(e => CurrentBusinessId > 0 && e.BusinessId == CurrentBusinessId);
            entity.HasOne<Business>().WithMany().HasForeignKey(e => e.BusinessId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.ToTable("Category");

            entity.Property(e => e.CatName)
                .HasMaxLength(50)
                .IsUnicode(false);
        });

        modelBuilder.Entity<Product>(entity =>
        {
            entity.HasQueryFilter(e => CurrentBusinessId > 0 && e.BusinessId == CurrentBusinessId);
            entity.HasOne<Business>().WithMany().HasForeignKey(e => e.BusinessId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.ToTable("Product", table =>
            {
                table.HasCheckConstraint("CK_Product_Price_NonNegative", "[Price] >= 0");
                table.HasCheckConstraint("CK_Product_StockQuantity_NonNegative", "[StockQuantity] >= 0");
                table.HasCheckConstraint("CK_Product_ReorderLevel_NonNegative", "[ReorderLevel] >= 0");
            });

            entity.HasIndex(e => new { e.BusinessId, e.ProductCode }).IsUnique();

            entity.Property(e => e.Price).HasColumnType("decimal(10, 2)");
            entity.Property(e => e.ProductCode)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.ProductName)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.StockQuantity).HasDefaultValue(0, "DF_Product_StockQuantity");
            entity.Property(e => e.ReorderLevel).HasDefaultValue(5, "DF_Product_ReorderLevel");

            entity.HasOne(d => d.Cat).WithMany(p => p.Products)
                .HasForeignKey(d => new { d.BusinessId, d.CatId })
                .HasPrincipalKey(p => new { p.BusinessId, p.CatId })
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_Product_Category");
        });

        modelBuilder.Entity<Sale>(entity =>
        {
            entity.ToTable("Sale");
            entity.HasQueryFilter(e => CurrentBusinessId > 0 && e.BusinessId == CurrentBusinessId);
            entity.HasOne<Business>().WithMany().HasForeignKey(e => e.BusinessId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(sale => sale.Cashier).WithMany()
                .HasForeignKey(sale => new { sale.BusinessId, sale.CashierId })
                .HasPrincipalKey(user => new { user.BusinessId, user.Id })
                .OnDelete(DeleteBehavior.Restrict);

            entity.Property(e => e.Amount).HasColumnType("decimal(11, 2)");
            entity.Property(e => e.InvoiceNo)
                .HasMaxLength(14)
                .IsUnicode(false);
        });

        modelBuilder.Entity<SaleDetail>(entity =>
        {
            entity.HasKey(e => new { e.SaleId, e.Lno });
            entity.HasQueryFilter(e => CurrentBusinessId > 0 && e.BusinessId == CurrentBusinessId);

            entity.ToTable("SaleDetail");

            entity.Property(e => e.Price).HasColumnType("decimal(10, 2)");

            entity.HasOne(d => d.Product).WithMany(p => p.SaleDetails)
                .HasForeignKey(d => new { d.BusinessId, d.ProductId })
                .HasPrincipalKey(p => new { p.BusinessId, p.ProductId })
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_SaleDetail_Product");

            entity.HasOne(d => d.Sale).WithMany(p => p.SaleDetails)
                .HasForeignKey(d => new { d.BusinessId, d.SaleId })
                .HasPrincipalKey(p => new { p.BusinessId, p.SaleId })
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_SaleDetail_Sale");
        });

    }
}
