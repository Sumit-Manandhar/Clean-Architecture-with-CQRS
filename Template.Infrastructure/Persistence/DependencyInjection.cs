using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Builder;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Template.Application.Contracts.Persistence.Authorization;
using Template.Application.Contracts.Persistence.Base;
using Template.Application.Contracts.Persistence.Dapper;
using Template.Application.Contracts.Persistence.Roles;
using Template.Application.Contracts.Persistence.Users;
using Template.Infrastructure.Auth.Permission;
using Template.Infrastructure.Middleware;
using Template.Infrastructure.Persistence.Dapper;
using Template.Infrastructure.Persistence.Dapper.DapperRepositories;
using Template.Infrastructure.Persistence.Initialization;
using Template.Infrastructure.Repository.Authorization;
using Template.Infrastructure.Repository.Base;
using Template.Infrastructure.Repository.Roles;
using Template.Infrastructure.Repository.Users;

namespace Template.Infrastructure.Persistance
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(
            this IServiceCollection services, IConfiguration config)
        {
            services.AddDbContext<ApplicationDbContext>(opts =>
                opts.UseSqlServer(config.GetConnectionString("DefaultConnection")));
            services.AddScoped<CurrentUserMiddleware>();
            services.AddScoped<ICurrentUser, CurrentUser>();
            services.AddScoped(sp => (ICurrentUserInitializer)sp.GetRequiredService<ICurrentUser>());
            services.AddSingleton<IAuthorizationPolicyProvider, PermissionPolicyProvider>();
            services.AddScoped<IAuthorizationHandler, PermissionAuthorizationHandler>();


            services.AddScoped<IRepositoryManager, RepositoryManager>();
            services.AddScoped<IRoleRepository, RoleRepository>();
            services.AddTransient<IUserAuthService, UserAuthService>();
            services.AddSingleton<DapperContext>();
            services.AddScoped<IDapperRepository, DapperRepository>();
            services.AddScoped<IDatabaseInitializer, DatabaseInitializer>();

            return services;
        }
        public static IApplicationBuilder UseInfrastructure(this IApplicationBuilder builder, IConfiguration config) =>
         builder
         .UseCurrentUser();

        internal static IApplicationBuilder UseCurrentUser(this IApplicationBuilder app) =>
            app.UseMiddleware<CurrentUserMiddleware>();

        public static async Task InitializeDatabasesAsync(this IServiceProvider services, CancellationToken cancellationToken = default)
        {
            // Create a new scope to retrieve scoped services
            using var scope = services.CreateScope();

            await scope.ServiceProvider.GetRequiredService<IDatabaseInitializer>()
                .InitializeDatabasesAsync(cancellationToken);
        }
    }
}
