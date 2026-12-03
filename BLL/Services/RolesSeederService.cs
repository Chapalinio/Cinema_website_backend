using Domain.Entities;
using Microsoft.AspNetCore.Identity;

namespace BLL.Services;

public class RolesSeederService(RoleManager<IdentityRole> roleManager, UserManager<User> userManager)
{
    public async Task SeedRolesAsync()
    {
        if (!await roleManager.RoleExistsAsync("Admin"))
        {
            await roleManager.CreateAsync(new IdentityRole("Admin"));
        }

        if (!await roleManager.RoleExistsAsync("Manager"))
        {
            await roleManager.CreateAsync(new IdentityRole("Manager"));
        }

        if (!await roleManager.RoleExistsAsync("User"))
        {
            await roleManager.CreateAsync(new IdentityRole("User"));
        }

        var admin = new User { UserName = "admin", Email = "reallyCoolAdmin666@gmail.com" };
        var manager = new User { UserName = "manager", Email = "reallyCoolManager666@gmail.com" };
        var adminResult = await userManager.CreateAsync(admin, "Admin123!");
        var managerResult = await userManager.CreateAsync(manager, "Manager123!");

        if (adminResult.Succeeded)
        {
            await userManager.AddToRoleAsync(admin, "Admin");
        }

        if (managerResult.Succeeded)
        {
            await userManager.AddToRoleAsync(manager, "Manager");
        }

    }
}
