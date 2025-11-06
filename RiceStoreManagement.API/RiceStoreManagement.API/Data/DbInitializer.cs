//// File: Data/DbInitializer.cs
//using RiceStoreManagement.API.Models;

//namespace RiceStoreManagement.API.Data
//{
//    public static class DbInitializer
//    {
//        public static void Seed(ApplicationDbContext context)
//        {
//            if (!context.Categories.Any())
//            {
//                context.Categories.AddRange(
//                    new Category { Name = "Boiled Rice", Description = "Daily use", CreatedAtUtc = DateTime.UtcNow },
//                    new Category { Name = "Basmati", Description = "Premium quality", CreatedAtUtc = DateTime.UtcNow }
//                );
//                context.SaveChanges();
//            }
//        }
//    }
//}
