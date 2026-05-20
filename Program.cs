using GreenCarWash.DAL;
using GreenCarWash.DAL.Interfaces;
using GreenCarWash.Data;
using GreenCarWash.Middleware;
using GreenCarWash.Services;
using GreenCarWash.Services.Interfaces;
using GreenCarWash.Validators;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using System.Text;

var builder = WebApplication.CreateBuilder(args);
// DATABASE — EF Core Code-First
builder.Services.AddDbContext<ApplicationContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection"),
        sqlOptions => sqlOptions.EnableRetryOnFailure()
    )
);
// JWT AUTHENTICATION
var jwtSecret   = builder.Configuration["JwtSettings:Secret"]
                  ?? throw new InvalidOperationException("JwtSettings:Secret is not configured.");
var jwtIssuer   = builder.Configuration["JwtSettings:Issuer"]   ?? "GreenCarWash";
var jwtAudience = builder.Configuration["JwtSettings:Audience"] ?? "GreenCarWashUsers";
var signingKey  = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSecret));

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme    = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.RequireHttpsMetadata      = false;
    options.SaveToken                 = true;
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuerSigningKey = true,
        IssuerSigningKey         = signingKey,
        ValidateIssuer           = true,
        ValidIssuer              = jwtIssuer,
        ValidateAudience         = true,
        ValidAudience            = jwtAudience,
        ValidateLifetime         = true,
        ClockSkew                = TimeSpan.Zero
    };
});

builder.Services.AddAuthorization();
// PASSWORD HASHER — ASP.NET Core Identity (PBKDF2 / SHA512)
builder.Services.AddSingleton<IPasswordHasher<object>, PasswordHasher<object>>();
// DAL — Data Access Layer
builder.Services.AddScoped<ICustomerRepository,  CustomerRepository>();
builder.Services.AddScoped<IWasherRepository,    WasherRepository>();
builder.Services.AddScoped<ICarRepository,       CarRepository>();
builder.Services.AddScoped<IBookingRepository,   BookingRepository>();
builder.Services.AddScoped<IPackageRepository,   PackageRepository>();
builder.Services.AddScoped<IAddOnRepository,     AddOnRepository>();
builder.Services.AddScoped<IReviewRepository,    ReviewRepository>();
builder.Services.AddScoped<IPromoCodeRepository, PromoCodeRepository>();
// SERVICES — Business Logic Layer
builder.Services.AddScoped<ICustomerService,     CustomerService>();
builder.Services.AddScoped<IBookingService,      BookingService>();
builder.Services.AddScoped<IWasherService,       WasherService>();
builder.Services.AddScoped<IReviewService,       ReviewService>();
builder.Services.AddScoped<IAdminService,        AdminService>();
builder.Services.AddScoped<IJwtTokenService,     JwtTokenService>();
builder.Services.AddScoped<IPaymentService,      PaymentService>();
// ── Email — SMTP via System.Net.Mail ──────────────────────────
builder.Services.AddScoped<IEmailService,        EmailService>();
// ── Notification — uses EmailService + Repositories ───────────
builder.Services.AddScoped<INotificationService, NotificationService>();
// VALIDATORS — Singleton (stateless)
builder.Services.AddSingleton<CustomerSchemaValidator>();
builder.Services.AddSingleton<BookingSchemaValidator>();
builder.Services.AddSingleton<ReviewSchemaValidator>();
// CONTROLLERS + SWAGGER WITH JWT AUTHORIZE BUTTON
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo { Title = "GreenCarWash API", Version = "v1" });

    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name        = "Authorization",
        Type        = SecuritySchemeType.ApiKey,
        Scheme      = "Bearer",
        In          = ParameterLocation.Header,
        Description = "Enter: Bearer {your token here}"
    });

    options.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" }
            },
            Array.Empty<string>()
        }
    });
});
// MIDDLEWARE PIPELINE
var app = builder.Build();

app.UseMiddleware<GlobalExceptionMiddleware>();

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