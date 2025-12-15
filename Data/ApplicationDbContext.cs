using FoodOrderingSystem.Models;
using Microsoft.EntityFrameworkCore;
using System;

namespace FoodOrderingSystem.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<Restaurant> Restaurants { get; set; }
        public DbSet<Dish> Dishes { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderItem> OrderItems { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Order>()
                .HasOne(o => o.User)
                .WithMany(u => u.Orders)
                .HasForeignKey(o => o.UserId);

            modelBuilder.Entity<Order>()
                .HasOne(o => o.Restaurant)
                .WithMany(r => r.Orders)
                .HasForeignKey(o => o.RestaurantId);

            modelBuilder.Entity<Dish>()
                .HasOne(d => d.Restaurant)
                .WithMany(r => r.Dishes)
                .HasForeignKey(d => d.RestaurantId);
            modelBuilder.Entity<Dish>()
                .Property(d => d.Price)
                .HasPrecision(10, 2);

            modelBuilder.Entity<OrderItem>()
                .HasOne(oi => oi.Order)
                .WithMany(o => o.OrderItems)
                .HasForeignKey(oi => oi.OrderId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<OrderItem>()
                .HasOne(oi => oi.Dish)
                .WithMany(d => d.OrderItems)
                .HasForeignKey(oi => oi.DishId)
                .OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<OrderItem>()
                .Property(oi => oi.Price)
                .HasPrecision(10, 2);

            modelBuilder.Entity<Order>()
                .Property(o => o.TotalAmount)
                .HasPrecision(10, 2);

            modelBuilder.Entity<User>().HasData(
                new User { Id = 1, Name = "Anna Ivanova", Email = "anna@example.com", Phone = "+7-900-000-00-01", Address = "ул. Пушкина, 1" },
                new User { Id = 2, Name = "Ivan Petrov", Email = "ivan@example.com", Phone = "+7-900-000-00-02", Address = "ул. Лесная, 5" },
                new User { Id = 3, Name = "Maria Sidorova", Email = "maria@example.com", Phone = "+7-900-000-00-03", Address = "пр. Мира, 10" }
            );

            modelBuilder.Entity<Restaurant>().HasData(
                new Restaurant { Id = 1, Name = "Pasta House", Address = "ул. Центральная, 10", Phone = "+7-495-111-11-11", Description = "Домашняя паста и пицца" },
                new Restaurant { Id = 2, Name = "Sushi City", Address = "ул. Речная, 25", Phone = "+7-495-222-22-22", Description = "Суши и роллы" },
                new Restaurant { Id = 3, Name = "Burger Lab", Address = "ул. Парковая, 7", Phone = "+7-495-333-33-33", Description = "Авторские бургеры" }
            );

            modelBuilder.Entity<Dish>().HasData(
                new Dish { Id = 1, Name = "Спагетти Карбонара", Description = "Классика с беконом и пармезаном", Price = 12.50m, RestaurantId = 1 },
                new Dish { Id = 2, Name = "Пицца Маргарита", Description = "Томатный соус, моцарелла, базилик", Price = 9.90m, RestaurantId = 1 },
                new Dish { Id = 3, Name = "Сет Сяке", Description = "Ассорти роллов с лососем", Price = 14.00m, RestaurantId = 2 },
                new Dish { Id = 4, Name = "Калифорния", Description = "Краб, огурец, авокадо", Price = 8.00m, RestaurantId = 2 },
                new Dish { Id = 5, Name = "Классический бургер", Description = "Говядина, сыр чеддер, соус", Price = 11.00m, RestaurantId = 3 },
                new Dish { Id = 6, Name = "Картофель фри", Description = "Хрустящий, с солью", Price = 4.50m, RestaurantId = 3 }
            );

            modelBuilder.Entity<Order>().HasData(
                new Order { Id = 1, UserId = 1, RestaurantId = 1, OrderDate = new DateTime(2024, 1, 10, 12, 0, 0, DateTimeKind.Utc), TotalAmount = 22.40m, Status = "Pending" },
                new Order { Id = 2, UserId = 2, RestaurantId = 2, OrderDate = new DateTime(2024, 1, 11, 15, 30, 0, DateTimeKind.Utc), TotalAmount = 22.00m, Status = "Preparing" },
                new Order { Id = 3, UserId = 3, RestaurantId = 3, OrderDate = new DateTime(2024, 1, 12, 18, 10, 0, DateTimeKind.Utc), TotalAmount = 15.50m, Status = "Delivered" }
            );

            modelBuilder.Entity<OrderItem>().HasData(
                new OrderItem { Id = 1, OrderId = 1, DishId = 1, Quantity = 1, Price = 12.50m },
                new OrderItem { Id = 2, OrderId = 1, DishId = 2, Quantity = 1, Price = 9.90m },
                new OrderItem { Id = 3, OrderId = 2, DishId = 3, Quantity = 1, Price = 14.00m },
                new OrderItem { Id = 4, OrderId = 2, DishId = 4, Quantity = 1, Price = 8.00m },
                new OrderItem { Id = 5, OrderId = 3, DishId = 5, Quantity = 1, Price = 11.00m },
                new OrderItem { Id = 6, OrderId = 3, DishId = 6, Quantity = 1, Price = 4.50m }
            );
        }
    }
}