using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;
using SLYMOVIE.APPLICATION.GenereService;
using SLYMOVIE.APPLICATION.jwt;
using SLYMOVIE.APPLICATION.Main;
using SLYMOVIE.APPLICATION.UserService;
using SLYMOVIE.CORE.Interfaces.Movie;
using SLYMOVIE.INFRASTRACTURE;
using System.Text;

namespace SLYMOVIE.Extentions
{
    public static class ServiceCollectionExtentions
    {
        public static IServiceCollection GetServices(
            this IServiceCollection services,
            IConfiguration configuration)
        {
            // ───── DbContext ─────
            services.AddDbContext<SylmovieContext>(options =>
                options.UseSqlServer(
                    configuration.GetConnectionString("Default")));

            var jwt = configuration.GetSection("Jwt");
            var key = Encoding.UTF8.GetBytes(jwt["Key"]!);

            services.AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultScheme = JwtBearerDefaults.AuthenticationScheme;
            })
            .AddJwtBearer(options =>
            {
                options.RequireHttpsMetadata = false;  // برای توسعه
                options.SaveToken = true;
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    ValidIssuer = jwt["Issuer"],
                    ValidAudience = jwt["Audience"],
                    IssuerSigningKey = new SymmetricSecurityKey(key),
                    ClockSkew = TimeSpan.Zero
                };

                // این خط خیلی مهمه برای دیباگ!
                options.Events = new JwtBearerEvents
                {
                    OnAuthenticationFailed = context =>
                    {
                        Console.WriteLine("JWT Authentication Failed: " + context.Exception.Message);
                        return Task.CompletedTask;
                    },
                    OnTokenValidated = context =>
                    {
                        Console.WriteLine("JWT Token Validated Successfully!");
                        return Task.CompletedTask;
                    }
                };
            });
            services.AddAuthorization();
            services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
            services.AddScoped<IUnitOfWork, UnitOfWork>();
            services.AddScoped<IJwtService, JwtService>();
            services.AddScoped<IGenereService, GenereService>();
            services.AddScoped<IUserService, UserService>();

            services.AddOpenApi(options =>
            {
                options.AddDocumentTransformer<BearerSecuritySchemeTransformer>();
            });


            return services;
        }
    }
}
