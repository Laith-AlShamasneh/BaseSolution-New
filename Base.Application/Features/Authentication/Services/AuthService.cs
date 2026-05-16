using Base.Application.Common.Constants;
using Base.Application.Common.DTOs;
using Base.Application.Common.Enums;
using Base.Application.Contracts.Authentication;
using Base.Application.Contracts.Persistence;
using Base.Application.Contracts.Security;
using Base.Application.Contracts.Storage;
using Base.Application.Contracts.System;
using Base.Application.Features.Authentication.DTOs.Requests;
using Base.Application.Features.Authentication.DTOs.Responses;
using Base.Application.Features.Authentication.Interfaces;
using Base.Domain.Common;
using Base.Domain.Entities.Authentication;

namespace Base.Application.Features.Authentication.Services;

public sealed class AuthService(
    IAuthRepository authRepository,
    IJwtService jwtService,
    IHashingService hashingService,
    IExternalAuthProviderFactory externalAuthProviderFactory,
    IStorageService storageService,
    IMessageProvider messageProvider,
    IUserContext userContext,
    IUnitOfWork unitOfWork)
    : IAuthService
{
    public async Task<ServiceResponse<AuthResponse>> RegisterInternalAsync(
    RegisterInternalRequest request,
    CancellationToken cancellationToken = default)
    {
        Guard.AgainstNull(request);
        Guard.AgainstNullOrWhiteSpace(request.Email);
        Guard.AgainstNullOrWhiteSpace(request.Password);

        var newSessionId = Guid.NewGuid().ToString("N");

        bool isEmailExist = await authRepository.CheckEmailExistAsync(
            request.Email,
            cancellationToken);

        if (isEmailExist)
        {
            return ServiceResponse<AuthResponse>.FailureResponse(
                OperationStatus.Conflict,
                messageProvider.Get(SystemMessages.Authentication.EmailAlreadyExists),
                ErrorCodes.Authentication.EMAIL_ALREADY_EXISTS);
        }

        string? profileImageUrl = null;

        if (request.ProfileImage is not null)
        {
            var uploadResult = await storageService.UploadAsync(
                request.ProfileImage,
                FileUploadType.UserProfileImage,
                cancellationToken);

            profileImageUrl = uploadResult.PublicUrl;
        }

        var passwordHash = hashingService.Hash(request.Password);

        long newUserId = 0;

        await unitOfWork.ExecuteAsync(async ct =>
        {
            var person = new Person
            {
                FirstName = request.FirstName,
                LastName = request.LastName,
                GenderId = request.GenderId,
                BirthDate = request.BirthDate,
                NationalityId = request.NationalityId,
                ProfilePicture = profileImageUrl
            };

            var personId = await authRepository.CreatePersonAsync(person, ct);

            var user = new User
            {
                PersonId = personId,
                Email = request.Email,
                PasswordHash = passwordHash,
                PhoneNumber = request.PhoneNumber,
                PreferredLanguageId = request.PreferredLanguageId ?? (int)Language.En
            };

            newUserId = await authRepository.CreateUserAsync(user, ct);

            await authRepository.AssignRoleAsync(
                new UserRole
                {
                    UserId = newUserId,
                    RoleId = request.RoleId
                },
                ct);

        }, cancellationToken);

        var userRoles = await authRepository.GetUserRolesAsync(newUserId, cancellationToken);

        var jwtUser = new JwtUser
        {
            UserId = newUserId,
            Email = request.Email,
            Roles = [.. userRoles.Keys],
            SessionId = newSessionId,
            TenantId = userContext.TenantId,
            IsExternalLogin = false,
            TokenIssuedAtUtc = DateTime.UtcNow
        };

        var accessToken = jwtService.GenerateAccessToken(jwtUser);
        var refreshToken = jwtService.GenerateRefreshToken();

        var response = new AuthResponse
        {
            FirstName = request.FirstName,
            LastName = request.LastName,
            Email = request.Email,
            PhoneNumber = request.PhoneNumber,
            ProfileImageUrl = profileImageUrl,
            Roles = userRoles,
            IsEmailVerified = false,
            IsPhoneNumberVerified = false,
            Tokens = new TokenResponse
            {
                AccessToken = accessToken,
                RefreshToken = refreshToken
            }
        };

        return ServiceResponse<AuthResponse>.SuccessResponse(
            response,
            messageProvider.Get(SystemMessages.Authentication.RegisterSuccess),
            OperationStatus.Created);
    }

    public async Task<ServiceResponse<AuthResponse>> RegisterExternalAsync(
    RegisterExternalRequest request,
    CancellationToken cancellationToken = default)
    {
        Guard.AgainstNull(request);
        Guard.AgainstNegativeOrZero(request.ProviderTypeId);
        Guard.AgainstNegativeOrZero(request.RoleId);

        var newSessionId = Guid.NewGuid().ToString("N");

        var provider = externalAuthProviderFactory.Get(request.ProviderTypeId);

        var externalUser = await provider.ValidateTokenAsync(
            request.IdentityToken,
            cancellationToken);

        if (externalUser is null)
        {
            return ServiceResponse<AuthResponse>.FailureResponse(
                OperationStatus.Unauthorized,
                messageProvider.Get(SystemMessages.Authentication.InvalidExternalToken),
                ErrorCodes.Authentication.TOKEN_INVALID);
        }

        bool isEmailExist = await authRepository.CheckEmailExistAsync(
            externalUser.Email,
            cancellationToken);

        if (isEmailExist)
        {
            return ServiceResponse<AuthResponse>.FailureResponse(
                OperationStatus.Conflict,
                messageProvider.Get(SystemMessages.Authentication.EmailAlreadyExists),
                ErrorCodes.Authentication.EMAIL_ALREADY_EXISTS);
        }

        string? profileImageUrl = externalUser.ProfileImageUrl;

        var passwordHash = hashingService.Hash(GenerateTemporaryPassword());

        long newUserId = 0;

        await unitOfWork.ExecuteAsync(async ct =>
        {
            int? nationalityId = null;

            if (!string.IsNullOrWhiteSpace(request.NationalityId) &&
                int.TryParse(request.NationalityId, out var parsed))
            {
                nationalityId = parsed;
            }

            var person = new Person
            {
                FirstName = externalUser.FirstName ?? string.Empty,
                LastName = externalUser.LastName ?? string.Empty,
                GenderId = request.GenderId ?? (int)Gender.Male,
                BirthDate = request.BirthDate,
                NationalityId = nationalityId,
                ProfilePicture = profileImageUrl
            };

            var personId = await authRepository.CreatePersonAsync(person, ct);

            var user = new User
            {
                PersonId = personId,
                Email = externalUser.Email,
                PasswordHash = passwordHash,
                PhoneNumber = request.PhoneNumber,
                PreferredLanguageId = request.PreferredLanguageId ?? (int)Language.En
            };

            newUserId = await authRepository.CreateUserAsync(user, ct);

            await authRepository.AssignRoleAsync(
                new UserRole
                {
                    UserId = newUserId,
                    RoleId = request.RoleId
                },
                ct);

            await authRepository.CreateExternalAccountAsync(
                new ExternalAccount
                {
                    UserId = newUserId,
                    ProviderTypeId = request.ProviderTypeId,
                    ProviderKey = externalUser.ProviderKey
                },
                ct);

        }, cancellationToken);

        var userRoles = await authRepository.GetUserRolesAsync(newUserId, cancellationToken);

        var jwtUser = new JwtUser
        {
            UserId = newUserId,
            Email = externalUser.Email,
            Roles = [.. userRoles.Keys],
            SessionId = newSessionId,
            TenantId = userContext.TenantId,
            IsExternalLogin = true,
            ExternalProvider = request.ProviderTypeId.ToString(),
            ExternalProviderKey = externalUser.ProviderKey,
            TokenIssuedAtUtc = DateTime.UtcNow
        };

        var accessToken = jwtService.GenerateAccessToken(jwtUser);
        var refreshToken = jwtService.GenerateRefreshToken();

        var response = new AuthResponse
        {
            FirstName = externalUser.FirstName ?? string.Empty,
            LastName = externalUser.LastName ?? string.Empty,
            Email = externalUser.Email,
            PhoneNumber = request.PhoneNumber,
            ProfileImageUrl = profileImageUrl,
            Roles = userRoles,
            IsEmailVerified = externalUser.IsEmailVerified,
            IsPhoneNumberVerified = false,
            Tokens = new TokenResponse
            {
                AccessToken = accessToken,
                RefreshToken = refreshToken
            }
        };

        return ServiceResponse<AuthResponse>.SuccessResponse(
            response,
            messageProvider.Get(SystemMessages.Authentication.RegisterSuccess),
            OperationStatus.Created);
    }

    public async Task<ServiceResponse<AuthResponse>> LoginInternalAsync(LoginInternalRequest request, CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();

    }
    public async Task<ServiceResponse<AuthResponse>> LoginExternalAsync(LoginExternalRequest request, CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }

    public async Task<TokenResponse> RefreshTokenAsync(string refreshToken, CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }

    #region Helper methods
    private static string GenerateTemporaryPassword()
    {
        const string chars = "abcdefghijklmnopqrstuvwxyz0123456789";
        var random = new Random();

        return new string([.. Enumerable.Range(0, 5).Select(_ => chars[random.Next(chars.Length)])]);
    }
    #endregion
}
