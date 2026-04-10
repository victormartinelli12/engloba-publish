using System.Text.Json.Serialization;
using EnglobaSystem.Api.Application.Injection;
using EnglobaSystem.Api.Infrastructure.Injection;
using EnglobaSystem.Api.Web.Endpoints;
using EnglobaSystem.Api.Web.Middleware;

var builder = WebApplication.CreateBuilder(args);

builder.Services.ConfigureHttpJsonOptions(options => {
    options.SerializerOptions.Converters.Add(new JsonStringEnumConverter());
});

builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddApplication();

var app = builder.Build();

app.UseMiddleware<ExceptionMiddleware>();

app.MapGet("/", () => "Hello World!");

app.MapMemberEndpoints();
app.MapReportEndpoints();
app.MapUserEndpoints();

app.Run();
