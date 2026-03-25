
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using SmartShelf.Apis.Errors;
using SmartShelf.Apis.Middlewares;
using SmartShelf.Repository.Data.Context;


namespace SmartShelf.Apis
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            #region Configure Services
            builder.Services.AddControllers();
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();
            builder.Services.AddDbContext<ApplicationDbContext>(options =>
            {
                options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
            });

            #region JWT Options
            builder.Services.AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;

            }).AddJwtBearer(options =>
            {
                options.TokenValidationParameters = new TokenValidationParameters()
                {
                    ValidateIssuer = true,
                    ValidIssuer = builder.Configuration["JWT:issuer"],
                    ValidateAudience = true,
                    ValidAudience = builder.Configuration["JWT:audience"],
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true

                };
            });
            #endregion

            #endregion

            #region  Validation Error Handling
            builder.Services.Configure<ApiBehaviorOptions>(options =>
               {
                   options.InvalidModelStateResponseFactory = actionContext =>
                   {
                       var errors = actionContext.ModelState
                                                 .Where(e => e.Value.Errors.Any())
                                                 .SelectMany(e => e.Value.Errors)
                                                 .Select(e => e.ErrorMessage)
                                                 .ToList();
                       return new BadRequestObjectResult(new ApiValidationErrorResponse { Errors = errors });
                   };
               }); 
            #endregion

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            #region Configure Kestrel Middlewares
            app.UseMiddleware<ExceptionMiddleware>();
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();
            app.UseStatusCodePagesWithRedirects("/Redirect/{0}");

            app.UseAuthentication();
            app.UseAuthorization();


            app.MapControllers();
            #endregion

            #region auto Update Database
            using var scope = app.Services.CreateScope();
            var service = scope.ServiceProvider;
            var DbContext = service.GetRequiredService<ApplicationDbContext>();
            var loggerFactory = service.GetRequiredService<ILoggerFactory>();

            try
            {
                await DbContext.Database.MigrateAsync();
            }
            catch (Exception ex)
            {
                var logger = loggerFactory.CreateLogger<Program>();
                logger.LogError(ex, "an error occured during apply the migration");

            }
            #endregion

            


            app.Run();
        }
    }
}
