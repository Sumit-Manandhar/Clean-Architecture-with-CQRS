using FluentValidation;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Template.Application.Common.Mapping;

namespace Template.Application.StartUp
{
    public static class DependencyInjections
    {
        public static IServiceCollection AddApplication(this IServiceCollection services)
        {
            var currentAssembly = typeof(DependencyInjections).Assembly;

            services.AddMediatR(cfg => cfg.RegisterServicesFromAssemblies(typeof(DependencyInjections).Assembly));
            services.AddValidatorsFromAssembly(currentAssembly);

            services.AddTransient(typeof(IPipelineBehavior<,>),
                typeof(ValidationBehaviour<,>));

            services.AddAutoMapper(cfg =>
            {
                cfg.AddProfile<MappingProfile>();
            });

            return services;
        }

    }
}
