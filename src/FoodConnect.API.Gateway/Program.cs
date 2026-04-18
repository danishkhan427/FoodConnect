using FoodConnect.Application.Interfaces;
using FoodConnect.Application.Interfaces.Repositories;
using FoodConnect.Application.Services;
using FoodConnect.Infrastructure.Data;
using FoodConnect.Infrastructure.Repositories;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using System.Text;
using System.Text.Json.Serialization;
using System.IO;
using Hangfire;
using Hangfire.SqlServer;
using Microsoft.AspNetCore.Server.Kestrel.Core;

var builder = WebApplication.CreateBuilder(args);
builder.WebHost.ConfigureKestrel(options =>
{
    // Force HTTP/1.1 only to avoid HTTP/2 protocol issues in dev
    options.ConfigureEndpointDefaults(lo =>
    {
        lo.Protocols = HttpProtocols.Http1;
    });
});
// Add services to the container
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
        options.JsonSerializerOptions.WriteIndented = true;
        options.JsonSerializerOptions.DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull;
    });
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "FoodConnect API", Version = "v1" });
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Description = "JWT Authorization header using the Bearer scheme",
        Name = "Authorization",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.ApiKey,
        Scheme = "Bearer"
    });
    c.AddSecurityRequirement(new OpenApiSecurityRequirement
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

// Database Configuration
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") 
    ?? "Server=DESKTOP-SJA6685\\SQLEXPRESS;Database=FoodConnectDB;Trusted_Connection=True;TrustServerCertificate=True;";

builder.Services.AddDbContext<FoodConnectDbContext>(options =>
    options.UseSqlServer(connectionString));

// JWT Authentication
var jwtKey = builder.Configuration["Jwt:Key"];
if (string.IsNullOrWhiteSpace(jwtKey))
{
    throw new InvalidOperationException("JWT key is missing. Configure 'Jwt:Key' in appsettings or environment variables.");
}
builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey)),
        ValidateIssuer = false,
        ValidateAudience = false,
        ClockSkew = TimeSpan.Zero
    };
});

builder.Services.AddAuthorization();

// CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowBlazorApp", policy =>
    {
        policy.WithOrigins("https://localhost:7001", "http://localhost:5001", "https://localhost:7000", "http://localhost:5000")
              .AllowAnyHeader()
              .AllowAnyMethod()
              .AllowCredentials();
    });
});

// Hangfire for Background Jobs
builder.Services.AddHangfire(configuration => configuration
    .SetDataCompatibilityLevel(CompatibilityLevel.Version_180)
    .UseSimpleAssemblyNameTypeSerializer()
    .UseRecommendedSerializerSettings()
    .UseSqlServerStorage(connectionString, new SqlServerStorageOptions
    {
        CommandBatchMaxTimeout = TimeSpan.FromMinutes(5),
        SlidingInvisibilityTimeout = TimeSpan.FromMinutes(5),
        QueuePollInterval = TimeSpan.Zero,
        UseRecommendedIsolationLevel = true,
        DisableGlobalLocks = true
    }));

builder.Services.AddHangfireServer();

// Register Repositories
builder.Services.AddScoped<FoodConnect.Application.Interfaces.Repositories.IUserRepository, FoodConnect.Infrastructure.Repositories.UserRepository>();
builder.Services.AddScoped<FoodConnect.Application.Interfaces.Repositories.IRestaurantRepository, FoodConnect.Infrastructure.Repositories.RestaurantRepository>();

// Register Email Service
builder.Services.AddScoped<FoodConnect.Application.Interfaces.IEmailService, FoodConnect.Application.Services.EmailService>();
builder.Services.AddScoped<FoodConnect.Application.Interfaces.Repositories.IDishRepository, FoodConnect.Infrastructure.Repositories.DishRepository>();
builder.Services.AddScoped<FoodConnect.Application.Interfaces.Repositories.IOrderRepository, FoodConnect.Infrastructure.Repositories.OrderRepository>();
builder.Services.AddScoped<FoodConnect.Application.Interfaces.Repositories.IOrderItemRepository, FoodConnect.Infrastructure.Repositories.OrderItemRepository>();
builder.Services.AddScoped<FoodConnect.Application.Interfaces.Repositories.IReviewRepository, FoodConnect.Infrastructure.Repositories.ReviewRepository>();
builder.Services.AddScoped<FoodConnect.Application.Interfaces.Repositories.ICoinRepository, FoodConnect.Infrastructure.Repositories.CoinRepository>();
builder.Services.AddScoped<FoodConnect.Application.Interfaces.Repositories.INotificationRepository, FoodConnect.Infrastructure.Repositories.NotificationRepository>();

// Register Services
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IRestaurantService, RestaurantService>();
builder.Services.AddScoped<IDishService, DishService>();
builder.Services.AddScoped<IOrderService, OrderService>();
builder.Services.AddScoped<IReviewService, ReviewService>();
builder.Services.AddScoped<ICoinService, CoinService>();
builder.Services.AddScoped<INotificationService, NotificationService>();
builder.Services.AddScoped<IAdminCommissionSettingRepository, AdminCommissionSettingRepository>();

var app = builder.Build();

// Configure the HTTP request pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// Configure static files for uploaded images
var wwwrootPath = Path.Combine(builder.Environment.ContentRootPath, "wwwroot");
if (!Directory.Exists(wwwrootPath))
{
    Directory.CreateDirectory(wwwrootPath);
}
app.UseStaticFiles(new StaticFileOptions
{
    FileProvider = new Microsoft.Extensions.FileProviders.PhysicalFileProvider(wwwrootPath),
    RequestPath = "",
    OnPrepareResponse = ctx =>
    {
        // Allow cross-origin requests for images
        ctx.Context.Response.Headers.Append("Access-Control-Allow-Origin", "*");
        ctx.Context.Response.Headers.Append("Cache-Control", "public,max-age=31536000");
    }
});

//app.UseHttpsRedirection();
app.UseCors("AllowBlazorApp");

app.UseAuthentication();
app.UseAuthorization();

app.UseHangfireDashboard("/hangfire");

app.MapControllers();

// Apply pending EF Core migrations for every environment so the database schema matches the model
// (e.g. new columns like Restaurants.Phone). Seeding stays development-only.
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<FoodConnectDbContext>();
    var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();

    try
    {
        await context.Database.MigrateAsync();
        logger.LogInformation("Database migrations applied successfully.");
    }
    catch (Exception ex)
    {
        logger.LogError(ex, "Database migration failed. Ensure SQL Server is reachable and the connection string is correct.");
    }

    // Ensure Restaurants.Phone exists even when __EFMigrationsHistory is out of sync or a migration was skipped
    try
    {
        await context.Database.ExecuteSqlRawAsync(@"
IF COL_LENGTH('dbo.Restaurants', 'Phone') IS NULL
BEGIN
    ALTER TABLE [dbo].[Restaurants] ADD [Phone] NVARCHAR(20) NOT NULL CONSTRAINT [DF_Restaurants_Phone] DEFAULT ('');
END");
        logger.LogInformation("Restaurants.Phone column verified.");
    }
    catch (Exception ex)
    {
        logger.LogError(ex, "Could not verify Restaurants.Phone column. Run add_restaurant_phone.sql manually if registration fails.");
    }

    if (app.Environment.IsDevelopment())
    {
        try
        {
            await FoodConnect.Infrastructure.Data.DbSeeder.SeedAsync(context);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "An error occurred while seeding the database.");
        }
    }
}

app.Run();

