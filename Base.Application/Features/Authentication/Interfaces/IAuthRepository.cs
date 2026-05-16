using Base.Domain.Entities.Authentication;

namespace Base.Application.Features.Authentication.Interfaces;

public interface IAuthRepository
{
    Task<bool> CheckEmailExistAsync(string email, CancellationToken cancellationToken = default);
    Task<long> CreatePersonAsync(Person person, CancellationToken cancellationToken = default);
    Task<long> CreateUserAsync(User user, CancellationToken cancellationToken = default);
    Task AssignRoleAsync(UserRole userRole, CancellationToken cancellationToken = default);
    Task<IReadOnlyDictionary<int, string>> GetUserRolesAsync(long userId, CancellationToken cancellationToken = default);
    Task CreateExternalAccountAsync(ExternalAccount externalAccount, CancellationToken cancellationToken = default);
}
