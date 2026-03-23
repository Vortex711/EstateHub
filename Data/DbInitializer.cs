using Microsoft.AspNetCore.Identity;

namespace EstateHub.Data
{
    public static class DbInitializer
    {
        public static async Task SeedRolesAsync(
            RoleManager<IdentityRole> roleManager)
        {
            string[] roles = { "Admin", "Agent", "User" };

            foreach(var role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                {
                    await roleManager.CreateAsync(new IdentityRole(role));
                }
            }
        }

        public static async Task SeedUsersAsync(UserManager<IdentityUser> userManager)
        {
            var adminEmail = "admin@test.com";
            var agentEmail = "agent@test.com";

            if (await userManager.FindByEmailAsync(adminEmail) == null)
            {
                var admin = new IdentityUser
                {
                    UserName = adminEmail,
                    Email = adminEmail
                };

                await userManager.CreateAsync(admin, "Admin@123");
                await userManager.AddToRoleAsync(admin, "Admin");
            }

            if (await userManager.FindByEmailAsync(agentEmail) == null)
            {
                var agent = new IdentityUser
                {
                    UserName = agentEmail,
                    Email = agentEmail
                };

                await userManager.CreateAsync(agent, "Agent@123");
                await userManager.AddToRoleAsync(agent, "Agent");
            }
        }
    }
}
