using Customer.Data;
using Customer.Repositories;
using Customer.Services;
using Customer.Validations;
using FluentValidation.AspNetCore;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Security.Cryptography;
using Microsoft.OpenApi.Models;

namespace Customer.Extensions
{
    public static class ServiceCollection
    {
        public static IServiceCollection AddCustomerServices(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddDbContext<CustomerDbContext>(opt =>
                opt.UseNpgsql(configuration.GetConnectionString("DefaultConnection")));

            services.AddScoped<ICustomerRepository, CustomerRepository>();

            services.AddHttpContextAccessor();
            services.AddTransient<AuthHeaderHandler>();

            var userBase = "http://localhost:7200/api/user/";

            services.AddHttpClient<ICustomerService, CustomerService>(c =>
            {
                c.BaseAddress = new Uri(userBase);
            })
            .AddHttpMessageHandler<AuthHeaderHandler>();

            return services;
        }

        public static IServiceCollection AddCustomerValidation(this IServiceCollection services)
        {
            services
                .AddFluentValidationAutoValidation()
                .AddFluentValidationClientsideAdapters();

            
            services.AddValidatorsFromAssemblyContaining<CustomerCreateDtoValidator>();
            services.AddValidatorsFromAssemblyContaining<CustomerUpdateDtoValidator>();
            return services;
        }

        public static IServiceCollection AddApiBehavior(this IServiceCollection services)
        {
            services.Configure<ApiBehaviorOptions>(options =>
            {
                options.InvalidModelStateResponseFactory = context =>
                {
                    var errors = context.ModelState
                        .Where(ms => ms.Value?.Errors.Count > 0)
                        .Select(ms => ms.Value!.Errors.First().ErrorMessage)
                        .ToList();

                    var response = new Customer.Models.ApiResponse<string>
                    {
                        Message = string.Join(" | ", errors),
                        ErrorCode = 400
                    };

                    return new BadRequestObjectResult(response);
                };
            });
            return services;
        }

        public static IServiceCollection AddJwtAuth(this IServiceCollection services, IConfiguration configuration)
        {
            var publicKeyPath = configuration["Jwt:PublicKeyPath"];
            if (string.IsNullOrWhiteSpace(publicKeyPath) || !File.Exists(publicKeyPath))
                throw new Exception("Public key tapılmadı");

            // RSA’yı dispose etme; runtime’da imza doğrulaması için lazım
            var rsa = RSA.Create();
            rsa.ImportFromPem(File.ReadAllText(publicKeyPath).ToCharArray());
            var rsaKey = new RsaSecurityKey(rsa);

            services
                .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
                .AddJwtBearer(opt =>
                {
                    opt.RequireHttpsMetadata = true;
                    opt.TokenValidationParameters = new TokenValidationParameters
                    {
                        ValidateIssuer = true,
                        ValidIssuer = configuration["Jwt:Issuer"],
                        ValidateAudience = true,
                        ValidAudience = configuration["Jwt:Audience"],
                        ValidateIssuerSigningKey = true,
                        IssuerSigningKey = rsaKey,
                        ValidateLifetime = true,
                        ClockSkew = TimeSpan.Zero
                    };
                });

            services.AddAuthorization();
            return services;
        }

        public static IServiceCollection AddSwaggerWithJwt(this IServiceCollection services)
        {
            services.AddEndpointsApiExplorer();
            services.AddSwaggerGen(opt =>
            {
                opt.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
                {
                    Name = "Authorization",
                    Type = SecuritySchemeType.ApiKey,
                    Scheme = "Bearer",
                    BearerFormat = "JWT",
                    In = ParameterLocation.Header,
                    Description = "Token formatı: Bearer {token}"
                });

                opt.AddSecurityRequirement(new OpenApiSecurityRequirement
                {
                    {
                        new OpenApiSecurityScheme
                        {
                            Reference = new OpenApiReference
                            {
                                Type = ReferenceType.SecurityScheme,
                                Id = "Bearer"
                            }
                        },
                        Array.Empty<string>()
                    }
                });
            });
            return services;
        }

    }
}
