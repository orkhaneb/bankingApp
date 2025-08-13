using Customer.Extensions;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services
    .AddCustomerServices(builder.Configuration)   
    .AddCustomerValidation()                      
    .AddApiBehavior()                            
    .AddJwtAuth(builder.Configuration)            
    .AddSwaggerWithJwt();                         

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
