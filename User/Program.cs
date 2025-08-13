using System.Security.Cryptography;
using FluentValidation;
using FluentValidation.AspNetCore;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using User.Extensions;
using User.Models;
using User.Validations;

var builder = WebApplication.CreateBuilder(args);

#region JWT - Public Key ilə doğrulama (Bearer)
var publicKeyPath = builder.Configuration["Jwt:PublicKeyPath"];
if (string.IsNullOrWhiteSpace(publicKeyPath) || !File.Exists(publicKeyPath))
    throw new FileNotFoundException("JWT public key file not found", publicKeyPath);

var rsaVerify = RSA.Create(); 
rsaVerify.ImportFromPem(File.ReadAllText(publicKeyPath).ToCharArray());

var verifyKey = new RsaSecurityKey(rsaVerify)
{
    CryptoProviderFactory = new CryptoProviderFactory { CacheSignatureProviders = true }
};

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(opt =>
    {
        opt.RequireHttpsMetadata = true;
        opt.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = builder.Configuration["Jwt:Issuer"],
            ValidateAudience = true,
            ValidAudience = builder.Configuration["Jwt:Audience"],
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = verifyKey,
            ValidateLifetime = true,
            ClockSkew = TimeSpan.Zero
        };
    });
#endregion

#region JWT - Private Key ilə imzalama (SigningCredentials)
builder.Services.AddSingleton<SigningCredentials>(_ =>
{
    var privatePath = builder.Configuration["Jwt:PrivateKeyPath"];
    if (string.IsNullOrWhiteSpace(privatePath) || !File.Exists(privatePath))
        throw new FileNotFoundException("JWT private key file not found", privatePath);

    var rsaSign = RSA.Create(); 
    rsaSign.ImportFromPem(File.ReadAllText(privatePath).ToCharArray());

    var signKey = new RsaSecurityKey(rsaSign)
    {
        CryptoProviderFactory = new CryptoProviderFactory { CacheSignatureProviders = true }
    };

    return new SigningCredentials(signKey, SecurityAlgorithms.RsaSha256);
});
#endregion

#region App xidmətləri
builder.Services.AddUserServices(builder.Configuration);
#endregion

#region Controllers + FluentValidation
builder.Services.AddControllers();
builder.Services.AddFluentValidationAutoValidation();
builder.Services.AddValidatorsFromAssemblyContaining<UserRegisterDtoValidator>();
#endregion

#region ModelState -> ApiResponse
builder.Services.Configure<ApiBehaviorOptions>(options =>
{
    options.InvalidModelStateResponseFactory = context =>
    {
        var errors = context.ModelState
            .Where(ms => ms.Value?.Errors.Count > 0)
            .Select(ms => ms.Value!.Errors.First().ErrorMessage)
            .ToList();

        var response = ApiResponse<string>.Fail(string.Join(" | ", errors), 400);
        return new BadRequestObjectResult(response);
    };
});
#endregion

#region Swagger + JWT
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(opt =>
{
    opt.SwaggerDoc("v1", new OpenApiInfo { Title = "User API", Version = "v1" });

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
#endregion

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
