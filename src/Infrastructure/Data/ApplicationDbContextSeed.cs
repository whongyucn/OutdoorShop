using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Ridgeline.ApplicationCore.Entities;

namespace Ridgeline.Infrastructure.Data;

public class ApplicationDbContextSeed
{
    public static async Task SeedAsync(ApplicationDbContext context, ILogger logger)
    {
        try
        {
            await context.Database.MigrateAsync();

            if (!await context.Brands.AnyAsync())
            {
                await context.Brands.AddRangeAsync(GetPreconfiguredBrands());
                await context.SaveChangesAsync();
            }

            if (!await context.Categories.AnyAsync())
            {
                await context.Categories.AddRangeAsync(GetPreconfiguredCategories());
                await context.SaveChangesAsync();
            }

            if (!await context.Products.AnyAsync())
            {
                await context.Products.AddRangeAsync(GetPreconfiguredProducts());
                await context.SaveChangesAsync();
            }

            if (!await context.ProductVariants.AnyAsync())
            {
                await context.ProductVariants.AddRangeAsync(GetPreconfiguredProductVariants());
                await context.SaveChangesAsync();
            }
        }
        catch (Exception ex)
        {
            logger.LogError(ex.Message);
            throw;
        }
    }

    private static IEnumerable<Brand> GetPreconfiguredBrands()
    {
        return new List<Brand>
        {
            new Brand { Name = ".NET" },
            new Brand { Name = "SQL Server" },
            new Brand { Name = "Azure" },
            new Brand { Name = "Docker" },
            new Brand { Name = "Git" }
        };
    }

    private static IEnumerable<Category> GetPreconfiguredCategories()
    {
        return new List<Category>
        {
            new Category { Name = "Jackets" },
            new Category { Name = "Shirts" },
            new Category { Name = "Pants" },
            new Category { Name = "Hats" },
            new Category { Name = "Gloves" },
            new Category { Name = "Footwear" }
        };
    }

    private static IEnumerable<Product> GetPreconfiguredProducts()
    {
        return new List<Product>
        {
            new Product
            {
                BrandId = 1,
                CategoryId = 1,
                Name = "Utility Outdoor Jacket",
                Description = "Outdoor jacket with a high collar, full front closure, and multiple zippered pockets.",
                Price = 189.99m,
                PictureUri = "http://productbaseurltobereplaced/images/products/1.png"
            },
            new Product
            {
                BrandId = 2,
                CategoryId = 1,
                Name = "Hooded Hiking Jacket",
                Description = "Hooded outdoor jacket with a full-length front zipper and two zippered hand pockets.",
                Price = 199.99m,
                PictureUri = "http://productbaseurltobereplaced/images/products/2.png"
            },
            new Product
            {
                BrandId = 3,
                CategoryId = 1,
                Name = "Fleece Jacket",
                Description = "Fleece jacket with a stand-up collar, full-length zipper, and two side pockets.",
                Price = 79.99m,
                PictureUri = "http://productbaseurltobereplaced/images/products/3.png"
            },
            new Product
            {
                BrandId = 4,
                CategoryId = 1,
                Name = "Hooded Outdoor Jacket",
                Description = "Hooded outdoor jacket with a full-length zipper and zippered side pockets.",
                Price = 119.99m,
                PictureUri = "http://productbaseurltobereplaced/images/products/4.png"
            },
            new Product
            {
                BrandId = 1,
                CategoryId = 2,
                Name = "Crew-Neck T-Shirt",
                Description = "Short-sleeve T-shirt with a simple crew neckline.",
                Price = 34.99m,
                PictureUri = "http://productbaseurltobereplaced/images/products/5.png"
            },
            new Product
            {
                BrandId = 2,
                CategoryId = 3,
                Name = "Outdoor Hiking Pants",
                Description = "Outdoor pants with a straight-leg cut, front pockets, and zippered cargo pockets.",
                Price = 69.99m,
                PictureUri = "http://productbaseurltobereplaced/images/products/6.png"
            },
            new Product
            {
                BrandId = 5,
                CategoryId = 1,
                Name = "Hooded Windbreaker",
                Description = "Lightweight hooded jacket with a front zipper and elasticated cuffs.",
                Price = 59.99m,
                PictureUri = "http://productbaseurltobereplaced/images/products/7.png"
            },
            new Product
            {
                BrandId = 3,
                CategoryId = 4,
                Name = "Wide-Brim Hiking Hat",
                Description = "Wide-brim hat with stitched panels and an adjustable band.",
                Price = 24.99m,
                PictureUri = "http://productbaseurltobereplaced/images/products/8.png"
            },
            new Product
            {
                BrandId = 4,
                CategoryId = 5,
                Name = "Outdoor Gloves",
                Description = "Full-finger gloves with reinforced palms and fingertips.",
                Price = 29.99m,
                PictureUri = "http://productbaseurltobereplaced/images/products/9.png"
            },
            new Product
            {
                BrandId = 1,
                CategoryId = 6,
                Name = "Trail Hiking Shoes",
                Description = "Low-cut hiking shoes with lace-up fastening and rugged outsoles.",
                Price = 129.99m,
                PictureUri = "http://productbaseurltobereplaced/images/products/10.png"
            }
        };
    }

    private static IEnumerable<ProductVariant> GetPreconfiguredProductVariants()
    {
        return new List<ProductVariant>
        {
            new ProductVariant { ProductId = 1, Color = "Black", Size = "M", Stock = 20 },
            new ProductVariant { ProductId = 1, Color = "Black", Size = "L", Stock = 18 },
            new ProductVariant { ProductId = 1, Color = "Navy", Size = "M", Stock = 10 },
            new ProductVariant { ProductId = 1, Color = "Navy", Size = "L", Stock = 7 },
            new ProductVariant { ProductId = 2, Color = "Navy", Size = "M", Stock = 15 },
            new ProductVariant { ProductId = 2, Color = "Navy", Size = "L", Stock = 9 },
            new ProductVariant { ProductId = 2, Color = "Black", Size = "M", Stock = 11 },
            new ProductVariant { ProductId = 3, Color = "Olive", Size = "M", Stock = 22 },
            new ProductVariant { ProductId = 4, Color = "Gray", Size = "M", Stock = 17 },
            new ProductVariant { ProductId = 4, Color = "Gray", Size = "L", Stock = 13 },
            new ProductVariant { ProductId = 5, Color = "Khaki", Size = "M", Stock = 30 },
            new ProductVariant { ProductId = 6, Color = "Charcoal", Size = "32", Stock = 16 },
            new ProductVariant { ProductId = 6, Color = "Charcoal", Size = "34", Stock = 12 },
            new ProductVariant { ProductId = 6, Color = "Khaki", Size = "32", Stock = 9 },
            new ProductVariant { ProductId = 7, Color = "Light Blue", Size = "M", Stock = 14 },
            new ProductVariant { ProductId = 7, Color = "Light Blue", Size = "L", Stock = 8 },
            new ProductVariant { ProductId = 7, Color = "Gray", Size = "M", Stock = 6 },
            new ProductVariant { ProductId = 8, Color = "Beige", Size = "One Size", Stock = 20 },
            new ProductVariant { ProductId = 9, Color = "Gray", Size = "M", Stock = 19 },
            new ProductVariant { ProductId = 10, Color = "Gray", Size = "42", Stock = 15 },
            new ProductVariant { ProductId = 10, Color = "Gray", Size = "43", Stock = 10 }
        };
    }
}
