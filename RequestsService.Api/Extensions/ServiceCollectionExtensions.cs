using Asp.Versioning;
using FluentValidation;
using FluentValidation.AspNetCore;
using Microsoft.Extensions.Logging;
using RequestsService.Application.Common.Interfaces;
using RequestsService.Domain.Repositories;
using RequestsService.Infrastructure.Messaging;
using RequestsService.Infrastructure.Persistence;

namespace RequestsService.Api.Extensions
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddRequestsServices(
            this IServiceCollection services,
            IConfiguration configuration)
        {
            #region 1. CONFIGURACION DE SERVICIOS (DI Container)

            // ===== LOGGING =====
            services.AddLogging(loggingBuilder =>
            {
                loggingBuilder.ClearProviders();
                loggingBuilder.AddConsole();
            });

            // ===== SWAGGER + API VERSIONING =====
            services.AddEndpointsApiExplorer();
            services.AddSwaggerGen(c =>
            {
                c.SwaggerDoc("v1", new() { Title = "RequestsService API", Version = "v1" });
                c.ResolveConflictingActions(apiDescriptions => apiDescriptions.First());
                c.EnableAnnotations();
            });

            services.AddApiVersioning(options =>
            {
                options.DefaultApiVersion = new ApiVersion(1, 0);
                options.AssumeDefaultVersionWhenUnspecified = true;
                options.ReportApiVersions = true;
            })
            .AddApiExplorer(options =>
            {
                options.GroupNameFormat = "'v'VVV";
                options.SubstituteApiVersionInUrl = true;
            });

            // ===== CLEAN ARCHITECTURE DI (Application + Infrastructure) =====
            services.AddMediatR(cfg =>
             {
                 // Ensamblado de Application, donde estan los handlers
                 cfg.RegisterServicesFromAssembly(
                     typeof(RequestsService.Application.Features.Solicitudes.Create.CreateSolicitudHandler).Assembly
                 );
             });

            // InMemory repo con Singleton 
            services.AddSingleton<ISolicitudRepository, InMemorySolicitudRepository>();

            // Configuration and Validation for Azure Queue
            services.Configure<AzureQueueOptions>(
                configuration.GetSection(AzureQueueOptions.SectionName));

            services.AddSingleton<IValidator<AzureQueueOptions>, AzureQueueOptionsValidator>();

            // Publisher de eventos a Azure Queue Storage
            services.AddScoped<IRequestCreatedPublisher, AzureQueueStoragePublisher>();

            // ===== VALIDATION (FluentValidation) =====
            services.AddValidatorsFromAssemblies(AppDomain.CurrentDomain.GetAssemblies());
            services.AddFluentValidationAutoValidation();

            // ===== CORS POLICIES =====
            services.AddCors(options =>
            {
                options.AddPolicy("RequestsService.Cors.Development", policy =>
                {
                    policy
                        .SetIsOriginAllowed(_ => true)   // Dev: permite cualquier origen
                        .AllowAnyMethod()
                        .AllowAnyHeader();
                });

                options.AddPolicy("RequestsService.Cors.Production", policy =>
                {
                    policy
                        .WithOrigins("https://mi-frontend.com", "https://otro-dominio.com")
                        .AllowAnyMethod()
                        .AllowAnyHeader();
                });
            });

            // ===== Enable  Controllers =====
            services.AddControllers();          

            return services;
            #endregion
        }
    }
}