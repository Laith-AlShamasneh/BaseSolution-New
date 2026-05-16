using Base.Application.Contracts.Authentication;
using Base.Application.Contracts.Communication;
using Base.Application.Contracts.Persistence;
using Base.Application.Contracts.Security;
using Base.Application.Contracts.Storage;
using Base.Application.Contracts.System;
using Base.Application.Features.Authentication.Interfaces;
using Base.Infrastructure.Persistence.Connection;
using Base.Infrastructure.Persistence.Execution;
using Base.Infrastructure.Persistence.UnitOfWork;
using Base.Infrastructure.Repositories.Authentication;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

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
        // SERVICES (INFRA IMPLEMENTATIONS)
        // -------------------------

        services.AddScoped<IJwtService, JwtService>();
        services.AddScoped<IHashingService, HashingService>();
        services.AddScoped<IStorageService, StorageService>();
        services.AddScoped<IExternalAuthService, ExternalAuthService>();
        services.AddScoped<IMessageProvider, MessageProvider>();
        services.AddScoped<ISmsService, SmsService>();
        services.AddScoped<IEmailService, EmailService>();
        services.AddScoped<IEncryptionService, EncryptionService>();
        services.AddScoped<ICacheService, CacheService>();
        services.AddScoped<IBackgroundJobService, BackgroundJobService>();

        return services;
    }
}
