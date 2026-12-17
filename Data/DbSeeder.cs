using Internet_Programciligi.Models;
using Microsoft.AspNetCore.Identity;

namespace Internet_Programciligi.Data
{
    public static class DbSeeder
    {
        public static async Task SeedAsync(IServiceProvider services)
        {
            var roleManager = services.GetRequiredService<RoleManager<IdentityRole<int>>>();
            var userManager = services.GetRequiredService<UserManager<User>>();

            string[] roles = { "Admin", "Teacher", "Student" };
            foreach (var roleName in roles)
            {
                if (!await roleManager.RoleExistsAsync(roleName))
                {
                    await roleManager.CreateAsync(new IdentityRole<int>(roleName));
                }
            }

            await CreateUserIfMissing(userManager, "admin", "Sistem Yöneticisi", "1234", "Admin");
            await CreateUserIfMissing(userManager, "ogretmen", "Ahmet Hoca", "1234", "Teacher");
            await CreateUserIfMissing(userManager, "ali", "Ali Yılmaz", "1234", "Student");
            await CreateUserIfMissing(userManager, "ayse", "Ayşe Demir", "1234", "Student");
        }

        private static async Task CreateUserIfMissing(
            UserManager<User> userManager,
            string userName,
            string fullName,
            string password,
            string role)
        {
            if (await userManager.FindByNameAsync(userName) == null)
            {
                var user = new User
                {
                    UserName = userName,
                    FullName = fullName
                };

                var result = await userManager.CreateAsync(user, password);
                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(user, role);
                }
            }
        }
    }
}
