using Microsoft.EntityFrameworkCore;
using StackExchange.Redis;
using Transaction.Caching;
using Transaction.Data;
using Transaction.Repositories;
using Transaction.Services;

namespace Transaction.Extensions
{
    public static class ServiceCollection
    {
        public static IServiceCollection AddTransactionServices(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddDbContext<TransactionDbContext>(opt =>
                opt.UseNpgsql(configuration.GetConnectionString("DefaultConnection")));

            services.AddScoped<ITransactionRepository, TransactionRepository>();

            services.AddHttpContextAccessor();
            services.AddTransient<AuthHeaderHandler>();



            services.AddSingleton<IConnectionMultiplexer>(_ =>
                ConnectionMultiplexer.Connect(
                    configuration.GetConnectionString("Redis") ?? "localhost:6379"
                )
            );
            services.AddSingleton<ITransactionCache, TransactionCache>();

            //customere istek atanda token elave edirik
            services.AddHttpClient<ITransactionService, TransactionService>(c =>
            {
                c.BaseAddress = new Uri("http://localhost:7200/api/customer/"); // Nginx gateway
            })
            .AddHttpMessageHandler<AuthHeaderHandler>();

            return services;
        }
    }
}
