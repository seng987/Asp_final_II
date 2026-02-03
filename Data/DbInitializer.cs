using EcommerceAPI.Models;
using Microsoft.EntityFrameworkCore;
using BCrypt.Net;

namespace EcommerceAPI.Data
{
    public static class DbInitializer
    {
        public static void Initialize(EcommerceDbContext context)
        {
            context.Database.Migrate();

            // Seed Users
            if (!context.Users.Any())
            {
                var users = new List<User>();
                for (int i = 1; i <= 10; i++)
                {
                    users.Add(new User
                    {
                        FullName = $"User {i}",
                        Email = $"user{i}@example.com",
                        PasswordHash = BCrypt.Net.BCrypt.HashPassword("Password123"),
                        Role = i == 1 ? "Admin" : "Customer"
                    });
                }
                context.Users.AddRange(users);
                context.SaveChanges();
            }

            // Seed Categories
            if (!context.Categories.Any())
            {
                var categories = new List<Category>();
                for (int i = 1; i <= 10; i++)
                {
                    categories.Add(new Category
                    {
                        CategoryName = $"Category {i}"
                    });
                }
                context.Categories.AddRange(categories);
                context.SaveChanges();
            }

            // Seed Products
            if (!context.Products.Any())
            {
                var categoryIds = context.Categories.Select(c => c.CategoryID).ToList();
                var products = new List<Product>();
                for (int i = 1; i <= 10; i++)
                {
                    products.Add(new Product
                    {
                        ProductName = $"Product {i}",
                        Price = 10.99m * i,
                        Stock = 100,
                        CategoryID = categoryIds[i - 1],
                        ImageURL = $"product{i}.jpg"
                    });
                }
                context.Products.AddRange(products);
                context.SaveChanges();
            }
            else
            {
                // Update existing products if they don't have ImageFile
                var productsToUpdate = context.Products.Where(p => string.IsNullOrEmpty(p.ImageURL)).ToList();
                if (productsToUpdate.Any())
                {
                    for (int i = 0; i < productsToUpdate.Count; i++)
                    {
                        productsToUpdate[i].ImageURL = $"product{i + 1}.jpg";
                    }
                    context.SaveChanges();
                }
            }

            // Seed Carts
            if (!context.Carts.Any())
            {
                var userIds = context.Users.Select(u => u.UserID).ToList();
                var carts = new List<Cart>();
                foreach (var userId in userIds)
                {
                    carts.Add(new Cart
                    {
                        UserID = userId,
                        CreatedAt = DateTime.UtcNow
                    });
                }
                context.Carts.AddRange(carts);
                context.SaveChanges();
            }

            // Seed CartItems
            if (!context.CartItems.Any())
            {
                var cartIds = context.Carts.Select(c => c.CartID).ToList();
                var productIds = context.Products.Select(p => p.ProductID).ToList();
                var cartItems = new List<CartItem>();
                for (int i = 0; i < Math.Min(cartIds.Count, productIds.Count); i++)
                {
                    cartItems.Add(new CartItem
                    {
                        CartID = cartIds[i],
                        ProductID = productIds[i],
                        Quantity = 1
                    });
                }
                context.CartItems.AddRange(cartItems);
                context.SaveChanges();
            }

            // Seed Orders
            if (!context.Orders.Any())
            {
                var userIds = context.Users.Select(u => u.UserID).ToList();
                var orders = new List<Order>();
                for (int i = 0; i < userIds.Count; i++)
                {
                    orders.Add(new Order
                    {
                        UserID = userIds[i],
                        OrderDate = DateTime.UtcNow,
                        SubTotal = 50.00m + i,
                        DiscountAll = 5.00m,
                        GrandTotal = 45.00m + i
                    });
                }
                context.Orders.AddRange(orders);
                context.SaveChanges();
            }

            // Seed OrderDetails
            if (!context.OrderDetails.Any())
            {
                var orderIds = context.Orders.Select(o => o.OrderID).ToList();
                var productIds = context.Products.Select(p => p.ProductID).ToList();
                var orderDetails = new List<OrderDetail>();
                for (int i = 0; i < Math.Min(orderIds.Count, productIds.Count); i++)
                {
                    orderDetails.Add(new OrderDetail
                    {
                        OrderID = orderIds[i],
                        ProductID = productIds[i],
                        Quantity = 1,
                        UnitPrice = 50.00m + i,
                        DiscountByItem = 0,
                        LineTotal = 50.00m + i
                    });
                }
                context.OrderDetails.AddRange(orderDetails);
                context.SaveChanges();
            }

            // Seed Payments
            if (!context.Payments.Any())
            {
                var orderIds = context.Orders.Select(o => o.OrderID).ToList();
                var payments = new List<Payment>();
                for (int i = 0; i < orderIds.Count; i++)
                {
                    payments.Add(new Payment
                    {
                        OrderID = orderIds[i],
                        PaymentType = "Credit Card",
                        PaymentStatus = "Completed"
                    });
                }
                context.Payments.AddRange(payments);
                context.SaveChanges();
            }

            // Seed Feedback
            if (!context.Feedbacks.Any())
            {
                var userIds = context.Users.Select(u => u.UserID).ToList();
                var feedbacks = new List<Feedback>();
                for (int i = 0; i < userIds.Count; i++)
                {
                    feedbacks.Add(new Feedback
                    {
                        UserID = userIds[i],
                        Comment = $"Great service! feedback {i + 1}",
                        CreatedAt = DateTime.UtcNow
                    });
                }
                context.Feedbacks.AddRange(feedbacks);
                context.SaveChanges();
            }
        }
    }
}
