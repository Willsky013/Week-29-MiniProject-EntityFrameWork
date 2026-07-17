using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Week_29_MiniProject_EntityFrameWork
{
    internal class MyDBContext : DbContext
    {
        string ConnectionString = "Server=(localdb)\\mssqllocaldb;Database=Lex2026june_2;Trusted_Connection=True;Integrated Security=True";

        public DbSet<Asset> Assets { get; set; }
        public DbSet<Office> Offices { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            // We tell the app to use the connectionstring.
            optionsBuilder.UseSqlServer(ConnectionString);
        }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Office>().HasData(
                new Office
                {
                    Id = 1,
                    Name = "Sweden Office",
                    Country = "Sweden",
                    Currency = "SEK"
                },

                new Office
                {
                    Id = 2,
                    Name = "USA Office",
                    Country = "USA",
                    Currency = "USD"
                },

                new Office
                {
                    Id = 3,
                    Name = "Germany Office",
                    Country = "Germany",
                    Currency = "EUR"
                },

                new Office
                {
                    Id = 4,
                    Name = "Turkey Office",
                    Country = "Turkey",
                    Currency = "TRY"
                }
            );

            modelBuilder.Entity<Asset>()
                .HasDiscriminator<string>("AssetType")
                .HasValue<Laptop>("Laptop")
                .HasValue<Desktop>("Desktop")
                .HasValue<Iphone>("iPhone")
                .HasValue<Samsung>("Samsung")
                .HasValue<Tablet>("Tablet");
        }
    }
}