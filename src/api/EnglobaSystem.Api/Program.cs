using System.Text;
using System.Text.Json.Serialization;
using EnglobaSystem.Api.Application.Injection;
using EnglobaSystem.Api.Domain.Out;
using EnglobaSystem.Api.Infrastructure.Data.Context;
using EnglobaSystem.Api.Infrastructure.Injection;
using EnglobaSystem.Api.Infrastructure.Services;
using EnglobaSystem.Api.Web.Endpoints;
using EnglobaSystem.Api.Web.Middleware;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

var builder = WebApplication.CreateBuilder(args);

var key = Encoding.ASCII.GetBytes(builder.Configuration["Jwt:Key"]!);

builder.Services.AddAuthentication(x =>
{
    x.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    x.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(x =>
{
    x.RequireHttpsMetadata = false; 
    x.SaveToken = true;
    x.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(key),
        ValidateIssuer = false,
        ValidateAudience = false
    };
});

builder.Services.AddAuthorization();
builder.Services.AddScoped<ITokenService, TokenService>();

builder.Services.ConfigureHttpJsonOptions(options => {
    options.SerializerOptions.PropertyNameCaseInsensitive = true; 
    options.SerializerOptions.PropertyNamingPolicy = null; 
    options.SerializerOptions.Converters.Add(new JsonStringEnumConverter());
});

builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddApplication();

builder.Services.AddCors(options =>
{
    options.AddPolicy("WebAppPolicy", policy =>
    {
        policy.WithOrigins("http://localhost:5249", "https://localhost:5250") 
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

var app = builder.Build();

async Task ApplyMigrations(WebApplication app)
{
    using var scope = app.Services.CreateScope();
    var db = scope.ServiceProvider.GetRequiredService<AppDbContex>();
    int retries = 5;

    while (retries > 0)
    {
        try
        {
            await db.Database.MigrateAsync();
            Console.WriteLine("✅ Banco de dados sincronizado com sucesso!");
            break;
        }
        catch (Exception ex)
        {
            retries--;
            Console.WriteLine($"⚠️ Aguardando banco de dados... Tentativas restantes: {retries}");
            await Task.Delay(5000); 
            if (retries == 0) throw;
        }
    }
}

app.UseCors("WebAppPolicy");

app.UseAuthentication();
app.UseAuthorization();

app.UseMiddleware<ExceptionMiddleware>();

app.MapMemberEndpoints();
app.MapReportEndpoints();
app.MapUserEndpoints();

await ApplyMigrations(app);

app.Run();

app.Run();
