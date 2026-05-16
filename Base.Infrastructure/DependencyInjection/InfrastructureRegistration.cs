using Base.Application.Contracts.Authentication;
using Base.Application.Contracts.Persistence;
using Base.Application.Contracts.Security;
using Base.Application.Contracts.Storage;
using Base.Application.Contracts.System;
using Base.Application.Features.Authentication.Interfaces;
using Base.Infrastructure.Persistence.Connection;
using Base.Infrastructure.Persistence.Execution;
using Base.Infrastructure.Persistence.UnitOfWork;
using Base.Infrastructure.Repositories.Authentication;
using Base.Infrastructure.Services.Authentication;
using Base.Infrastructure.Services.Authentication.External;
using Base.Infrastructure.Services.Security;
using Base.Infrastructure.Services.Storage;
using Base.Infrastructure.Services.System.BackgroundJobs;
using Base.Infrastructure.Services.System.Cache;
using Base.Infrastructure.Services.System.Message;
using Microsoft.Extensions.DependencyInjection;
using Base.Application.Common.Options;
using Microsoft.Extensions.Configuration;
using Base.Application.Contracts.Communication.Sms;
using Base.Application.Contracts.Communication.Eamil;
using Base.Infrastructure.Services.Communication.Eamil;
using Base.Infrastructure.Services.Communication.Sms;

namespace Base.Infrastructure.DependencyInjection;

public static class InfrastructureRegistration
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        // -------------------------
        // CONNECTION
        // -------------------------
        services.AddSingleton<ISqlConnectionFactory, SqlConnectionFactory>();

        // -------------------------
        // UNIT OF WORK
        // -------------------------
        services.AddScoped<IUnitOfWork, UnitOfWork>();

        services.AddScoped<IUnitOfWorkAccessor>(sp =>
            (IUnitOfWorkAccessor)sp.GetRequiredService<IUnitOfWork>());

        // -------------------------
        // DAPPER EXECUTOR
        // -------------------------
        services.AddScoped<IDapperExecutor, DapperExecutor>();

        // -------------------------
        // REPOSITORIES
        // -------------------------
        services.AddScoped<IAuthRepository, AuthRepository>();

        // -------------------------
        // OPTIONS (CONFIG BINDING)
        // -------------------------
        services.Configure<JwtOptions>(
            configuration.GetSection("Jwt"));

        services.Configure<StorageOptions>(
            configuration.GetSection("Storage"));

        services.Configure<CacheOptions>(
            configuration.GetSection("Cache"));

        services.Configure<BackgroundJobsOptions>(
            configuration.GetSection("BackgroundJobs"));

        services.Configure<EncryptionOption>(
            configuration.GetSection("Encryption"));

        services.Configure<ExternalAuthOptions>(
            configuration.GetSection("ExternalAuthProviders"));

        services.Configure<EmailOptions>(
            configuration.GetSection("Email"));

        // -------------------------
        // AUTH / SECURITY SERVICES
        // -------------------------
        services.AddScoped<IJwtService, JwtService>();
        services.AddScoped<IHashingService, HashingService>();
        services.AddScoped<IEncryptionService, EncryptionService>();

        // -------------------------
        // STORAGE / CACHE
        // -------------------------
        services.AddScoped<IStorageService, StorageService>();
        services.AddScoped<ICacheService, CacheService>();

        // -------------------------
        // EXTERNAL AUTH
        // -------------------------
        services.AddScoped<IExternalAuthProviderFactory, ExternalAuthProviderFactory>();

        // -------------------------
        // COMMUNICATION (EMAIL SYSTEM)
        // -------------------------
        services.AddSingleton<IEmailQueue, EmailQueue>();
        services.AddScoped<IEmailService, EmailService>();
        services.AddHostedService<EmailBackgroundWorker>();

        services.AddSingleton<ISmsQueue, SmsQueue>();
        services.AddScoped<ISmsService, SmsService>();
        services.AddHostedService<SmsBackgroundWorker>();

        // -------------------------
        // System
        // -------------------------
        services.AddScoped<IBackgroundJobService, BackgroundJobService>();
        services.AddScoped<IMessageProvider, MessageProvider>();

        return services;
    }
}
