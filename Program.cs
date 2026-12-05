using HM_webapi_7.Midleware;
using HM_webapi_7.Model; 
using HM_webapi_7.ServicesInterfaces.Db;
using HM_webapi_7.ServicesInterfaces.Auth;
using HM_webapi_7.ServicesInterfaces.Token;
using Microsoft.AspNetCore.Mvc; 
using Microsoft.EntityFrameworkCore;
using HM_webapi_7.ServicesInterfaces.ProductImages;
using HM_webapi_7.ServicesInterfaces.Email;
using HM_webapi_7.ServicesInterfaces.EmailConfirmation;
using HM_webapi_7.Authorization;
using HM_webapi_7.Cqrs.Abstractions;
using HM_webapi_7.Cqrs.Products.Commands;
using HM_webapi_7.Cqrs.Products.Queries;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.IdentityModel.Tokens;
using System.Text;
namespace HM_webapi_7
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            builder.Services.AddControllers();
            builder.Services.Configure<ApiBehaviorOptions>(options =>
            {
                options.InvalidModelStateResponseFactory = context =>
                {
                    var errors = context.ModelState
                        .Where(x => x.Value != null && x.Value.Errors.Count > 0)
                        .ToDictionary(
                            x => x.Key,
                            x => x.Value!.Errors.Select(e => e.ErrorMessage).ToArray());

                    return new BadRequestObjectResult(new
                    {
                        Status = 400,
                        message = "Validation failed",
                        errors
                    });
                };
            });
            // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
            builder.Services.AddOpenApi();
            builder.Services.AddAutoMapper(cfg => { }, typeof(ProductProfile));

            builder.Services.AddDbContext<ProductsDbContext>(options =>
    options.UseNpgsql(
        "Host=localhost;Port=5432;Database=Shop;Username=postgres;Password=1111"
    ));
            builder.Services.AddScoped<IDbServis, DbServis>();
            builder.Services.AddScoped<IProductImages, ProductImagesServis>();
            builder.Services.AddScoped<IAuthServis, AuthServis>();
            builder.Services.AddScoped<ITokenServis, TokenServis>();
            builder.Services.AddScoped<IEmailServis, EmailServis>();

            builder.Services.AddScoped<IQueryHandler<GetProductsQuery, List<ProductEntity>>, GetProductsQueryHandler>();
            builder.Services.AddScoped<ICommandHandler<AddProductCommand, Guid>, AddProductCommandHandler>();
            builder.Services.AddScoped<ICommandHandler<UpdateProductCommand, bool>, UpdateProductCommandHandler>();
            builder.Services.AddScoped<ICommandHandler<DeleteProductCommand, bool>, DeleteProductCommandHandler>();
            builder.Services.AddScoped<IEmailConfirmationServis, EmailConfirmationServis>();

            builder.Services
                .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
                .AddJwtBearer(options =>
                {
                    options.MapInboundClaims = false;
                    options.TokenValidationParameters = new TokenValidationParameters
                    {
                        ValidateIssuer = true,
                        ValidIssuer = builder.Configuration["Jwt:Issuer"],
                        ValidateAudience = true,
                        ValidAudience = builder.Configuration["Jwt:Audience"],
                        ValidateLifetime = true,
                        ValidateIssuerSigningKey = true,
                        IssuerSigningKey = new SymmetricSecurityKey(
                            Encoding.UTF8.GetBytes(builder.Configuration["Jwt:SecretKey"]!)),
                        ClockSkew = TimeSpan.Zero
                    };
                });

            builder.Services.AddAuthorization(options =>
            {
                options.AddPolicy(AuthPolicies.ConfirmedEmail, policy =>
                    policy.RequireAuthenticatedUser().AddRequirements(new ConfirmedEmailRequirement()));
            });
            builder.Services.AddScoped<IAuthorizationHandler, ConfirmedEmailHandler>();
            builder.Services.AddSingleton<IAuthorizationMiddlewareResultHandler, ApiAuthorizationResultHandler>();

            var app = builder.Build();
            
            app.UseMiddleware<CheckRequestOnExeptionsMidleware>();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();
            }

            app.UseHttpsRedirection();

            app.UseAuthentication();
            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}
