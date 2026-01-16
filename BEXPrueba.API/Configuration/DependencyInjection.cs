using BEXPrueba.Application.DTOs.City;
using BEXPrueba.Application.DTOs.Country;
using BEXPrueba.Application.DTOs.State;
using BEXPrueba.Application.Mapping;
using BEXPrueba.Application.Services;
using BEXPrueba.Application.Services.Contracts;
using BEXPrueba.Application.Validators.City;
using BEXPrueba.Application.Validators.Country;
using BEXPrueba.Application.Validators.State;
using BEXPrueba.Domain.Interfaces;
using BEXPrueba.Infrastructure.Data;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System.Reflection;

namespace BEXPrueba.API.Configuration
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddApplicationServices(this IServiceCollection services)
        {
            // AutoMapper
            services.AddAutoMapper(typeof(MappingProfile));

            // Servicios de aplicación
            services.AddScoped<ICountryService, CountryService>();
            services.AddScoped<IStateService, StateService>();
            services.AddScoped<ICityService, CityService>();

            // FluentValidation
            services.AddScoped<IValidator<CreateCountryDTO>, CreateCountryDTOValidator>();
            services.AddScoped<IValidator<UpdateCountryDTO>, UpdateCountryDTOValidator>();
            services.AddScoped<IValidator<CreateStateDTO>, CreateStateDTOValidator>();
            services.AddScoped<IValidator<UpdateStateDTO>, UpdateStateDTOValidator>();
            services.AddScoped<IValidator<CreateCityDTO>, CreateCityDTOValidator>();
            services.AddScoped<IValidator<UpdateCityDTO>, UpdateCityDTOValidator>();

            return services;
        }

        public static IServiceCollection AddInfrastructureServices(
            this IServiceCollection services,
            IConfiguration configuration
        )
        {
            // DbContext
            var connectionString = configuration.GetConnectionString("DefaultConnection");

            // Configurar versión de MySQL
            var serverVersion = new MySqlServerVersion(new Version(8, 0, 40));

            // DbContext con MySQL usando Pomelo
            services.AddDbContext<ApplicationDbContext>(options =>
                options.UseMySql(connectionString, serverVersion));


            // Unit of Work
            services.AddScoped<IUnitOfWork, UnitOfWork>();

            return services;
        }

        public static IServiceCollection AddApiServices(this IServiceCollection services)
        {
            // Controllers
            services.AddControllers();

            // Swagger
            services.AddEndpointsApiExplorer();

            services.AddSwaggerGen(options =>
            {
                options.SwaggerDoc("v1", new()
                {
                    Title = "BEX Prueba técnica",
                    Version = "v1",
                    Description = "API RESTful para gestionar Paises, departamentos y Ciudades con Clean Architecture y principios SOLID",
                    Contact = new()
                    {
                        Name = "Camilo Rivera",
                        Email = "camilo2986@gmail.com"
                    }
                });

                // Incluir comentarios XML
                var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
                var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
                if (File.Exists(xmlPath))
                {
                    options.IncludeXmlComments(xmlPath);
                }
            });

            // CORS
            services.AddCors(options =>
            {
                options.AddPolicy("AllowAll", builder =>
                {
                    builder.AllowAnyOrigin()
                           .AllowAnyMethod()
                           .AllowAnyHeader();
                });
            });

            return services;
        }
    }
}
