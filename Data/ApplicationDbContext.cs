using Microsoft.EntityFrameworkCore;
using Sales_DataBase.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;

namespace Sales_DataBase.Data
{
    internal class ApplicationDbContext : DbContext
    {
   
        
            public DbSet<Customer> Customers { get; set; }
            public DbSet<Product> Products { get; set; }
            public DbSet<Sales> Sales { get; set; }
            public DbSet<Store> Stores { get; set; }


            protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
            {
                optionsBuilder.UseSqlServer(
                    @"Data Source=localhost;
                  Initial Catalog=SalesDatabase;
                  Integrated Security=True;
                  Trust Server Certificate=True;");
            }

            protected override void OnModelCreating(ModelBuilder modelBuilder)
            {
                base.OnModelCreating(modelBuilder);

                modelBuilder.Entity<Customer>()
                    .Property(e => e.Name)
                    .HasMaxLength(100)
                    .IsUnicode(true);
                modelBuilder.Entity<Customer>()
                    .Property(e => e.Email)
                    .HasMaxLength(80)
                    .IsUnicode(false);


                modelBuilder.Entity<Product>()
                    .Property(e => e.Name)
                    .HasMaxLength(50)
                    .IsUnicode(true);


                modelBuilder.Entity<Store>()
                    .Property(e => e.Name)
                    .HasMaxLength(80)
                    .IsUnicode(true);



                modelBuilder.Entity<Sales>()
                    .HasOne(e => e.Customer)
                    .WithMany(e => e.Sales)
                    .HasForeignKey(e => e.CustomerId);

                modelBuilder.Entity<Sales>()
                    .HasOne(e => e.Product)
                    .WithMany(e => e.Sales)
                    .HasForeignKey(e => e.ProductId);

                modelBuilder.Entity<Sales>()
                    .HasOne(e => e.Store)
                    .WithMany(e => e.Sales)
                    .HasForeignKey(e => e.StoreId);

            }


        }
    }
