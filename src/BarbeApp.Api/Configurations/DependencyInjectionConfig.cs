// BarbeApp.Api/Configurations/DependencyInjectionConfig.cs

using BarbeApp.Application.Abstractions;
using BarbeApp.Infrastructure.Services;
using BarbeApp.Domain.Interfaces;
using BarbeApp.Infrastructure.Data.Repositories; // Para os Repositórios
using Microsoft.Extensions.DependencyInjection;
using MediatR;
using System.Reflection;

namespace BarbeApp.Api.Configurations
{
    public static class DependencyInjectionConfig
    {
        public static IServiceCollection AddApplicationServices(this IServiceCollection services)
        {
            
            services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(ITokenService).Assembly) // AQUI ESTÁ A CORREÇÃO!
            );

            services.AddScoped<IAuthService, AuthService>();
            services.AddScoped<ITokenService, TokenService>();
            services.AddScoped<IAgendamentoRepository, AgendamentoRepository>();
            return services;
        }
    }
}
