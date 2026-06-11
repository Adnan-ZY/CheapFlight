using Template.Infrastructure.Data;
using Template.Application.Services;
using Template.Application.Interfaces;
using Template.Infrastructure.Services;
using Microsoft.EntityFrameworkCore;
using Serilog;
using System.Text; // <-- NEW: For encoding the JWT key
using Microsoft.AspNetCore.Authentication.JwtBearer; // <-- NEW: For JWT authentication
using Microsoft.IdentityModel.Tokens; // <-- NEW: For token validation parameters

var builder = WebApplication.CreateBuilder(args);

// Services.
builder.Services.AddControllers();
builder.Services.AddOpenApi();
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddExceptionHandler<Template.Api.Middlewares.GlobalExceptionHandler>();
builder.Services.AddProblemDetails();
builder.Host.UseSerilog((context, configuration) =>
    configuration.ReadFrom.Configuration(context.Configuration));

// DI
builder.Services.AddHttpClient<IExternalFlightClient, Template.Infrastructure.ExternalClients.DuffelFlightClient>();
builder.Services.AddScoped<IFlightSearchService, FlightAggregatorService>();
builder.Services.AddScoped<IPasswordService, PasswordService>();
builder.Services.AddScoped<ITokenService, TokenService>();
builder.Services.AddMemoryCache();

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
            .AllowAnyMethod()
            .AllowAnyHeader();
    });
});

// <-- NEW: Configure JWT Authentication Services -->
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = builder.Configuration["Jwt:Issuer"],
            ValidAudience = builder.Configuration["Jwt:Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]!))
        };
    });
builder.Services.AddHostedService<Template.Infrastructure.BackgroundServices.FlightCheckWorker>();
builder.Services.AddAuthorization();
// <-- End of new services -->


var app = builder.Build();

// Http req pipeline 

app.UseSerilogRequestLogging();
app.UseExceptionHandler();
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/openapi/v1.json", "Template API");
    });
}

app.UseCors("AllowAll");

// <-- NEW: Add Authentication and Authorization to the pipeline -->
// These must come AFTER UseCors and BEFORE MapControllers.
app.UseAuthentication();
app.UseAuthorization();
// <-- End of new middleware -->

app.MapControllers();

app.Run();