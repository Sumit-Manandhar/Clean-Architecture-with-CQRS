using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Template.Domain.Entity.Users.DatabaseObject;
using Template.Infrastructure.Persistance;
using Template.Shared.Enumerations;

namespace Template.Infrastructure.Persistence.Initialization
{
    internal class DatabaseInitializer : IDatabaseInitializer
    {
        private readonly IServiceProvider _serviceProvider;

        public DatabaseInitializer(IServiceProvider serviceProvider)
        {
            _serviceProvider = serviceProvider;
        }

        public async Task InitializeDatabasesAsync(CancellationToken cancellationToken)
        {
            using var scope = _serviceProvider.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
            var logger = scope.ServiceProvider.GetRequiredService<ILogger<DatabaseInitializer>>();

            try
            {
                logger.LogInformation("Ensuring Database is created.");
                await context.Database.EnsureCreatedAsync();

                logger.LogInformation("Seeding Roles");
                await AddRoleAsync(roleManager, "SuperAdmin");
                await AddRoleAsync(roleManager, "Admin");
                await AddRoleAsync(roleManager, "Customer");

                logger.LogInformation("Seeding admin user");
                var superAdminEmail = "Snowcap@SnowcapDigital.com";
                if (await userManager.FindByEmailAsync(superAdminEmail) == null)
                {
                    var superAdminUser = new ApplicationUser
                    {
                        FirstName = "Snowcap",
                        LastName = "",
                        Email = superAdminEmail,
                        NormalizedEmail = superAdminEmail.ToUpper(),
                        EmailConfirmed = true,
                        UserName = "Snowcap",
                        Status = UserStatus.Active,
                        NormalizedUserName = "SNOWCAP",
                        SecurityStamp = Guid.NewGuid().ToString(),
                    };

                    var result = await userManager.CreateAsync(superAdminUser, "Snowcap@123");
                    if (result.Succeeded)
                    {
                        logger.LogInformation("Assigning SuperAdmin role to the SuperAdmin user.");
                        await userManager.AddToRoleAsync(superAdminUser, "SuperAdmin");
                    }

                    else
                    {
                        logger.LogError("Failed to create SuperAdmin user: {Errors}", string.Join(", ", result.Errors.Select(e => e.Description)));
                    }

                    var adminEmail = "ECommerce@Vlife.com";
                    var adminUser = new ApplicationUser
                    {
                        FirstName = "Vlife",
                        LastName = "",
                        Email = adminEmail,
                        NormalizedEmail = adminEmail.ToUpper(),
                        EmailConfirmed = true,
                        Status = UserStatus.Active,
                        UserName = "Vlife",
                        NormalizedUserName = "VLIFE",
                        SecurityStamp = Guid.NewGuid().ToString(),
                    };
                    var adminResult = await userManager.CreateAsync(adminUser, "Admin@123");

                    if (adminResult.Succeeded)
                    {
                        logger.LogInformation("Assigning Admin role to the Admin user.");
                        await userManager.AddToRoleAsync(adminUser, "Admin");

                        await context.SaveChangesAsync();
                    }

                    else
                    {
                        logger.LogError("Failed to create Admin user: {Errors}", string.Join(", ", result.Errors.Select(e => e.Description)));
                    }
                }
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "An error occurred while seeding the database");
            }
        }
        private static async Task AddRoleAsync(RoleManager<IdentityRole> roleManager, string roleName)
        {
            if (!await roleManager.RoleExistsAsync(roleName))
            {
                var result = await roleManager.CreateAsync(new IdentityRole(roleName));
                if (!result.Succeeded)
                {
                    throw new Exception($"Failed to create role '{roleName}' : {string.Join(", ", result.Errors.Select(x => x.Description))}");
                }
            }
        }
    }
}
