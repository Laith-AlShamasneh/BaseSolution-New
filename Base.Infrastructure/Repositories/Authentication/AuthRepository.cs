using Base.Application.Features.Authentication.Interfaces;
using Base.Domain.Entities.Authentication;
using Base.Infrastructure.Persistence.Execution;

namespace Base.Infrastructure.Repositories.Authentication;

internal sealed class AuthRepository(IDapperExecutor db) : IAuthRepository
{
    private readonly IDapperExecutor _db = db;

    public async Task<bool> CheckEmailExistAsync(
        string email,
        CancellationToken cancellationToken = default)
    {
        var result = await _db.QuerySingleAsync<bool>(
            "usp_Auth_CheckEmailExists",
            new { Email = email },
            ct: cancellationToken);

        return result;
    }

    public async Task<long> CreatePersonAsync(
        Person person,
        CancellationToken cancellationToken = default)
    {
        var personId = await _db.QuerySingleAsync<long>(
            "usp_Auth_CreatePerson",
            new
            {
                person.FirstName,
                person.LastName,
                person.GenderId,
                person.BirthDate,
                person.NationalityId,
                person.ProfilePicture
            },
            ct: cancellationToken);

        return personId;
    }

    public async Task<long> CreateUserAsync(
        User user,
        CancellationToken cancellationToken = default)
    {
        var userId = await _db.QuerySingleAsync<long>(
            "usp_Auth_CreateUser",
            new
            {
                user.PersonId,
                user.Email,
                user.PasswordHash,
                user.PhoneNumber,
                user.PreferredLanguageId
            },
            ct: cancellationToken);

        return userId;
    }

    public async Task AssignRoleAsync(
        UserRole userRole,
        CancellationToken cancellationToken = default)
    {
        await _db.ExecuteAsync(
            "usp_Auth_AssignRole",
            new
            {
                userRole.UserId,
                userRole.RoleId
            },
            ct: cancellationToken);
    }

    public async Task<IReadOnlyDictionary<int, string>> GetUserRolesAsync(
        long userId,
        CancellationToken cancellationToken = default)
    {
        var result = await _db.QueryListAsync<(int RoleId, string RoleName)>(
            "usp_Auth_GetUserRoles",
            new { UserId = userId },
            ct: cancellationToken);

        return result.ToDictionary(x => x.RoleId, x => x.RoleName);
    }

    public async Task CreateExternalAccountAsync(
        ExternalAccount externalAccount,
        CancellationToken cancellationToken = default)
    {
        await _db.ExecuteAsync(
            "usp_Auth_CreateExternalAccount",
            new
            {
                externalAccount.UserId,
                externalAccount.ProviderTypeId,
                externalAccount.ProviderKey
            },
            ct: cancellationToken);
    }
}
