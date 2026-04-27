using Microsoft.EntityFrameworkCore;
using Entites.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using Repositories.Config;
using Microsoft.EntityFrameworkCore.Diagnostics;
namespace Repositories
{
    public class RepositoryContext:IdentityDbContext<IdentityUser>//Identity kütüphanesinden IdentityDbContext ve Identity User çözdük.
    {
        public RepositoryContext(DbContextOptions<RepositoryContext> options):base(options)
        {
            
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Product>()
                .Property(p => p.Name)
                .HasMaxLength(50);

            modelBuilder.Entity<Category>()
                .Property(c => c.Name)
                .HasMaxLength(30);

            modelBuilder.Entity<Category>()
                .HasData(
                new Category { CategoryId = 1, Name = "Elektronik" },
                new Category { CategoryId = 2, Name = "Book" }

                );

            modelBuilder.Entity<Product>()
                 .HasData(
                 new Product { ProductId = 1, Name = "Laptop", Price = 10000, Summary = "Güçlü bir laptop", ImageUrl = "/img/1.jpg", CategoryId = 1,ShowCase=true },
                 new Product { ProductId = 2, Name = "Telefon", Price = 5000, Summary = "Yüksek performanslı bir telefon", ImageUrl = "/img/2.jpg", CategoryId = 1,ShowCase=true },
                 new Product { ProductId = 3, Name = "Kitap", Price = 50, Summary = "Eğitici bir kitap", ImageUrl = "/img/3.jpg", CategoryId = 2,ShowCase=true }
                 );
            modelBuilder.Entity<Comment>()
                .HasData(
                new Comment { Id = 1, Customer = "Ahmet", Content = "Harika bir ürün!", Date = new DateTime(2023,1,1), ProductId = 1 },
                new Comment { Id = 2, Customer = "Ayşe", Content = "Fiyatı biraz yüksek.", Date = new DateTime(2024,3,5), ProductId = 1 },
                new Comment { Id = 3, Customer = "Mehmet", Content = "Çok kullanışlı.", Date = new DateTime(2026,2,20), ProductId = 2 }
                );
            modelBuilder.ApplyConfiguration(new IdentityRoleConfig());

        }
        //Bu metodu Uygulamada migration alırken new Database gibi alanları dinamik veri girişi sanıp Hata Vermesin diye göremzden gelmesi için yazdık.....
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.ConfigureWarnings(w=>w.Ignore(RelationalEventId.PendingModelChangesWarning));
        }

        public DbSet<Product> Products { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Comment> Comments { get; set; }
        public DbSet<Order> Orders { get; set; }
    }
}
