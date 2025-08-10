using Microsoft.AspNetCore.Identity;
namespace ProyectoRoles.Models
{
    public class DbInitializer
    {
        public static async Task Initialize(RoleManager<IdentityRole> roleManager,
        UserManager<ApplicationUser> userManager)
        {
            string[] roleNames = { "Admin", "Usuario" };
            foreach (var roleName in roleNames)
            {
                var roleExist = await roleManager.RoleExistsAsync(roleName);
                if (!roleExist)
                {
                    await roleManager.CreateAsync(new IdentityRole(roleName));
                }
            }
            var user = new ApplicationUser
            {
                UserName = "admin@example.com",
                Email = "admin@example.com",
                EmailConfirmed = true
            };
            string userPWD = "Admin123$";
            var _user = await userManager.FindByEmailAsync("admin@example.com");
            if (_user == null)
            {
                var createPowerUser = await userManager.CreateAsync(user, userPWD);
                if (createPowerUser.Succeeded)
                {
                    await userManager.AddToRoleAsync(user, "Admin");
                }
            }
        }
    }
}
