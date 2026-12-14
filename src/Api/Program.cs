using Api.Extensions;
using Application;
using Infrastructure;
using Infrastructure.Authentication;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// Add services
builder.Services.AddFrontendCors(builder.Configuration);
builder.Services.AddJwtAuthentication(builder.Configuration);
builder.Services.AddAuthorization();

var jwt = builder.Configuration.GetSection(JwtOptions.SectionName).Get<JwtOptions>() ?? throw new InvalidOperationException("Jwt configuration not found.");

if (Encoding.UTF8.GetByteCount(jwt.Key) < 32)
    throw new InvalidOperationException(
        "Jwt:Key must contain at least 32 bytes.");

builder.Services
    .AddApi()
    .AddApplication()
    .AddInfrastructure(builder.Configuration);

var app = builder.Build();

// Configure pipeline
app.UseApi();

app.Run();