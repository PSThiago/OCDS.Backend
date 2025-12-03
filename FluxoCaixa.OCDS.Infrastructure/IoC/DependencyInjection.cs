using FluxoCaixa.OCDS.Application.Services;
using FluxoCaixa.OCDS.Application.Interfaces;
using FluxoCaixa.OCDS.Application.Services;
using FluxoCaixa.OCDS.Domain.Interfaces.Repositories;
using FluxoCaixa.OCDS.Application.Auditing;
using FluxoCaixa.OCDS.Application.Repositories;
using FluxoCaixa.OCDS.Application.Security;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using FluxoCaixa.OCDS.Infrastructure.Repositories;
using FluentValidation;
using FluxoCaixa.OCDS.Application.DTOs;
using FluxoCaixa.OCDS.Application.Validators.Auth;
using FluxoCaixa.OCDS.Application.Validators.Category;
using FluxoCaixa.OCDS.Application.Validators.Transaction;
using FluxoCaixa.OCDS.Infrastructure.Data;

namespace FluxoCaixa.OCDS.Application.IoC
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddDatabase(configuration)
                    .AddSecurity()
                    .AddRepositories()
                    .AddValidators()
                    .AddApplicationServices();

            return services;
        }

        private static IServiceCollection AddDatabase(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddScoped<AuditInterceptor>();
            services.AddDbContext<AppDbContext>((sp, options) =>
            {
                var interceptor = sp.GetRequiredService<AuditInterceptor>();
                options.UseNpgsql(configuration.GetConnectionString("DefaultConnection"))
                       .AddInterceptors(interceptor);
            });
            return services;
        }

        private static IServiceCollection AddValidators(this IServiceCollection services)
        {
            services.AddScoped<IValidator<TransactionCreateDTO>, TransactionCreateValidator>();
            services.AddScoped<IValidator<RegisterRequestDTO>, RegisterRequestValidator>();
            services.AddScoped<IValidator<CategoryCreateDTO>, CategoryCreateValidator>();
            return services;
        }

        private static IServiceCollection AddSecurity(this IServiceCollection services)
        {
            services.AddScoped<ICurrentUserService, CurrentUserService>();
            return services;
        }

        private static IServiceCollection AddRepositories(this IServiceCollection services)
        {
            services.AddScoped<ITransactionRepository, TransactionRepository>();
            services.AddScoped<ICategoryRepository, CategoryRepository>();
            services.AddScoped<IMemberRepository, MemberRepository>();
            return services;
        }

        private static IServiceCollection AddApplicationServices(this IServiceCollection services)
        {
            services.AddScoped<IAuthService, AuthService>();
            services.AddScoped<ITransactionService, TransactionService>();
            services.AddScoped<ICategoryService, CategoryService>();
            return services;
        }
    }
}