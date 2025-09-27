using Repositeries.Main.Interface;
using Repositeries.Main;
using Services.Auth;
using Repos.repos.Interfaces;
using Repos.repos.Classes;
using Services.BankCustomer;

namespace Presentation.Extensions
{
    public static class ServiceExtensions
    {
        public static IServiceCollection RepoServices(this IServiceCollection services)
        {
            services.AddScoped(typeof(IMainRepo<>), typeof(MainRepo<>));
            services.AddScoped<IBankCustomerRepo, BankCustomerRepo>();
            services.AddScoped<IBankCustomerService, BankCustomerService>();
            services.AddScoped<IAuthRepo, AuthRepo>();
            services.AddScoped<IAuthService, AuthService>();

            return services;
        }
    }
}
