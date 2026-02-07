using AutoMapper;
using KandyKaffe.MessageBus;
using KandyKaffe.Services.OrderAPI;
using KandyKaffe.Services.OrderAPI.Data;
using KandyKaffe.Services.OrderAPI.Extensions;
using KandyKaffe.Services.OrderAPI.Service;
using KandyKaffe.Services.OrderAPI.Service.IService;
using KandyKaffe.Services.OrderAPI.Utility;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddDbContext<AppDbContext>(option =>
{
    option.UseSqlServer(builder.Configuration.GetConnectionString("DevConnection"));
});
IMapper mapper = MappingConfig.RegisterMaps().CreateMapper();
builder.Services.AddSingleton(mapper);
builder.Services.AddAutoMapper(AppDomain.CurrentDomain.GetAssemblies());
builder.Services.AddScoped<IProductService, ProductService>();
builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<BackendApiAuthenticationHttpClientHandler>();
builder.Services.AddScoped<IMessageBus>(sp => 
    new MessageBus(builder.Configuration.GetValue<string>("ServiceBusConnectionString")));

// Add HttpClient with error handling for missing configuration
var productApiUrl = builder.Configuration["ServiceUrls:ProductAPI"];
if (!string.IsNullOrEmpty(productApiUrl))
{
    builder.Services.AddHttpClient("Product", u => u.BaseAddress = new Uri(productApiUrl))
        .AddHttpMessageHandler<BackendApiAuthenticationHttpClientHandler>();
}
else
{
    // Add a dummy HttpClient if ProductAPI URL is not configured
    // This prevents Swagger from failing during schema generation
    builder.Services.AddHttpClient("Product", u => u.BaseAddress = new Uri("https://localhost:7005"))
        .AddHttpMessageHandler<BackendApiAuthenticationHttpClientHandler>();
}

builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles;
        options.JsonSerializerOptions.DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull;
    });
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(option =>
{
    option.AddSecurityDefinition(name: JwtBearerDefaults.AuthenticationScheme, securityScheme: new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Description = "Enter the Bearer Authorization string with Bearer and Generated-JWT-Token",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.ApiKey,
        Scheme = "Bearer"
    });
    option.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = JwtBearerDefaults.AuthenticationScheme
                }
            }, new string[]{}
        }
    });
    
    // Configure Swagger to handle circular references and complex DTOs
    option.CustomSchemaIds(type => type.FullName);
    option.UseAllOfToExtendReferenceSchemas();
});

WebApplicationBuilderExtensions.AddAppAuthentication(builder);
builder.Services.AddAuthorization();

var app = builder.Build();

// Configure the HTTP request pipeline.
app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "KandyKaffe.Services.OrderAPI v1");
    c.RoutePrefix = string.Empty;
});

Stripe.StripeConfiguration.ApiKey = builder.Configuration.GetSection("Stripe:secretKey").Get<string>();
app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

ApplyMigration();

app.Run();


void ApplyMigration()
{
    try
    {
        using (var scope = app.Services.CreateScope())
        {
            var _db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

            if (_db.Database.GetPendingMigrations().Count() > 0)
            {
                _db.Database.Migrate();
            }
        }
    }
    catch (Exception ex)
    {
        // Log the error but don't crash the application
        Console.WriteLine($"Migration failed: {ex.Message}");
        Console.WriteLine("Application will continue without applying migrations.");
    }
}
