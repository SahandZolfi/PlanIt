using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Mvc.ApiExplorer;
using Microsoft.AspNetCore.Mvc.Versioning;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using PlanIt.Application.IRepositories;
using PlanIt.Application.MapperProfiles;
using PlanIt.Application.Middlewares;
using PlanIt.Persistence.DataBaseContext;
using PlanIt.Persistence.Repositories;
using Serilog;
using Serilog.Events;
using System.Text;

namespace PlanIt.Server
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            //Setting Serilog as the logger
            string logsDirectory = $"{Environment.CurrentDirectory}\\logs";
            if (!Directory.Exists(logsDirectory))
                Directory.CreateDirectory(logsDirectory);
            Log.Logger = new LoggerConfiguration().WriteTo.File(path: $"{logsDirectory}\\log-.txt", rollingInterval: RollingInterval.Day, restrictedToMinimumLevel: Serilog.Events.LogEventLevel.Information).MinimumLevel.Override("Microsoft", LogEventLevel.Warning).MinimumLevel.Override("Microsoft.Hosting.Lifetime", LogEventLevel.Warning).CreateLogger();
            builder.Host.UseSerilog();

            // Add services to the container.

            //Adding DataBase Service
            builder.Services.AddDbContext<PlanItDBContext>(x => x.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

            //Registering CORS Policies
            builder.Services.AddCors(x => x.AddPolicy("Allow All", p => p.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader()));

          

            //Apply Versioning
            builder.Services.AddApiVersioning(opt =>
            {
                opt.AssumeDefaultVersionWhenUnspecified = true;
                opt.DefaultApiVersion = new Microsoft.AspNetCore.Mvc.ApiVersion(1, 0);
                opt.ReportApiVersions = true;
                opt.ApiVersionReader = ApiVersionReader.Combine(
                    new UrlSegmentApiVersionReader());
            });

            builder.Services.AddVersionedApiExplorer(options =>
            {
                options.GroupNameFormat = "'v'V";
                options.SubstituteApiVersionInUrl = true;
            });

            //Registering Automapper profile
            builder.Services.AddAutoMapper(typeof(MapperInitializer));

            //Dependency Injection
            builder.Services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
            builder.Services.AddScoped<IUserRepository, UserRepository>();
            builder.Services.AddScoped<IRoleRepository, RoleRepository>();
            builder.Services.AddScoped<ITaskGroupRepository, TaskGroupRepository>();
            builder.Services.AddScoped<ITaskItemRepository, TaskItemRepository>();
            builder.Services.AddScoped<IAuthManager, AuthManager>();

            builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(opt => opt.TokenValidationParameters = new()
            {
                ValidateIssuer = true,
                ValidateActor = true,
                ValidateLifetime = true,
                ValidateIssuerSigningKey = true,
                ValidIssuer = builder.Configuration["JwtSettings:Issuer"],
                ValidAudience = builder.Configuration["JwtSettings:Audience"],
                IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["JwtSettings:Key"]))
            });

            //Caching
            builder.Services.AddResponseCaching();
            builder.Services.AddHttpCacheHeaders(expireOpt =>
            {
                expireOpt.MaxAge = 120;
                expireOpt.CacheLocation = Marvin.Cache.Headers.CacheLocation.Private;
            }, validationOpt =>
            {
                validationOpt.MustRevalidate = true;
            });

            builder.Services.AddControllers(config => config.CacheProfiles.Add("120SecondDuration", new Microsoft.AspNetCore.Mvc.CacheProfile
            {
                Duration = 120,

            })).AddNewtonsoftJson(x => x.SerializerSettings.ReferenceLoopHandling = Newtonsoft.Json.ReferenceLoopHandling.Ignore);
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen(options =>
            {
                options.AddSecurityDefinition(JwtBearerDefaults.AuthenticationScheme, new OpenApiSecurityScheme
                {
                    Description = @"JWT Authorization header using the Bearer scheme. \n
                      Enter 'Bearer' [space] and then your token in the text input below.
                      Example: 'Bearer 12345abcdef'",
                    Name = "Authorization",
                    In = ParameterLocation.Header,
                    Type = SecuritySchemeType.ApiKey,
                    Scheme = JwtBearerDefaults.AuthenticationScheme
                });

                options.AddSecurityRequirement(new OpenApiSecurityRequirement
                {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference {
                                Type = ReferenceType.SecurityScheme,
                                Id = JwtBearerDefaults.AuthenticationScheme
                            },
                Scheme = "0auth2",
                Name = JwtBearerDefaults.AuthenticationScheme,
                In = ParameterLocation.Header
            },
            new List<string>()
        }
    });
            });

            var app = builder.Build();


            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            //using CORE policy
            app.UseCors("Allow All");

            //Applying Caching
            app.UseResponseCaching();
            app.UseHttpCacheHeaders();

            app.UseSerilogRequestLogging();

            

            //make app to use middlewares
            app.UseMiddleware<ExceptionMiddleware>();

            app.UseHttpsRedirection();

            app.UseAuthentication();
            app.UseAuthorization();


            app.MapControllers();

            Log.Logger.Information("Application is getting started!");
            app.Run();
        }
    }
}
