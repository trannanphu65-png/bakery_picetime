using Microsoft.AspNetCore.Identity;
using PiceTimeFullMVC.Data;
using PiceTimeFullMVC.Models;

namespace PiceTimeFullMVC.Data;

public static class SeedData
{
    public static async Task Initialize(IServiceProvider serviceProvider)
    {
        var context = serviceProvider.GetRequiredService<ApplicationDbContext>();
        await context.Database.EnsureCreatedAsync();
        if (!context.Product.Any())
        {
            context.Product.AddRange(
                new Product
                {
                    Name = "Mousse Bắp",
                    Price = 550000m,
                    Description = "Bánh mousse với vị bắp ngọt ngào, size 20cm hoặc 16cm.",
                    ImageUrl = "https://the350f.com/wp-content/uploads/2026/02/CT-Bap-O-1.jpg"
                },
                new Product
                {
                    Name = "Tiramisu",
                    Price = 580000m,
                    Description = "Bánh tiramisu cổ điển với cà phê và mascarpone, size 20cm hoặc 16cm.",
                    ImageUrl = "https://the350f.com/wp-content/uploads/2025/05/ChiTietTiramisu-3.jpg"
                },
                new Product
                {
                    Name = "Mousse Dưa lưới",
                    Price = 580000m,
                    Description = "Bánh mousse với dưa lưới tươi mát, size 20cm hoặc 16cm.",
                    ImageUrl = "https://the350f.com/wp-content/uploads/2025/05/CT-Dua-1.jpg"
                },
                new Product
                {
                    Name = "Mousse Dâu",
                    Price = 540000m,
                    Description = "Bánh mousse với dâu tây đỏ tươi, size 20cm hoặc 16cm.",
                    ImageUrl = "https://the350f.com/wp-content/uploads/2025/05/CT-Dau-3.jpg"
                },
                new Product
                {
                    Name = "Mousse Nhãn",
                    Price = 520000m,
                    Description = "Bánh mousse với nhãn ngọt lịm, size 20cm hoặc 16cm.",
                    ImageUrl = "https://the350f.com/wp-content/uploads/2025/05/NHAN-ko-mam-xoi.jpg"
                },
                new Product
                {
                    Name = "Mousse Xoài",
                    Price = 530000m,
                    Description = "Bánh mousse với xoài chín vàng, size 20cm hoặc 16cm.",
                    ImageUrl = "https://the350f.com/wp-content/uploads/2025/05/Ban-sao-cua-_IMG2338-copy.jpg"
                },
                new Product
                {
                    Name = "Mousse Bưởi hồng",
                    Price = 580000m,
                    Description = "Bánh mousse với bưởi hồng thơm ngon, size 20cm hoặc 16cm.",
                    ImageUrl = "https://the350f.com/wp-content/uploads/2025/05/CTBuoiHong-4.jpg"
                },
                new Product
                {
                    Name = "Mousse Blueberry",
                    Price = 520000m,
                    Description = "Bánh mousse với blueberry tươi, size 20cm hoặc 16cm.",
                    ImageUrl = "https://the350f.com/wp-content/uploads/2025/05/CTVietQuat-2.jpg"
                },
                new Product
                {
                    Name = "Giftset 6 Mix Vị",
                    Price = 500000m,
                    Description = "Set quà 6 vị mousse mix.",
                    ImageUrl = "https://the350f.com/wp-content/uploads/2025/10/CT-GS6-7-560x593-1.jpg"
                },
                new Product
                {
                    Name = "Giftset 6 (Nguyên set)",
                    Price = 480000m,
                    Description = "Set quà 6 vị mousse nguyên set.",
                    ImageUrl = "https://the350f.com/wp-content/uploads/2025/10/GS6-CT1-scaled.jpg"
                }
            );
            await context.SaveChangesAsync();
        }
        var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();
        var userManager = serviceProvider.GetRequiredService<UserManager<IdentityUser>>();

        string[] roleNames = { "Admin", "User" };
        IdentityResult roleResult;

        foreach (var roleName in roleNames)
        {
            var roleExist = await roleManager.RoleExistsAsync(roleName);
            if (!roleExist)
            {
                roleResult = await roleManager.CreateAsync(new IdentityRole(roleName));
            }
        }

        var adminUser = new IdentityUser
        {
            UserName = "admin@example.com",
            Email = "admin@example.com",
            EmailConfirmed = true
        };

        string adminPassword = "Admin123!";

        var user = await userManager.FindByEmailAsync("admin@example.com");

        if (user == null)
        {
            var createAdminUser = await userManager.CreateAsync(adminUser, adminPassword);
            if (createAdminUser.Succeeded)
            {
                await userManager.AddToRoleAsync(adminUser, "Admin");
            }
        }
    }
}