using Base.Application.Features.Authentication.DTOs.Requests;
using FluentValidation;

namespace Base.Application.Features.Authentication.Validators;

public sealed class RegisterExternalValidator
    : AbstractValidator<RegisterExternalRequest>
{
    public RegisterExternalValidator()
    {
        RuleFor(x => x.ProviderTypeId)
            .GreaterThan(0);

        RuleFor(x => x.IdentityToken)
            .NotEmpty();

        RuleFor(x => x.RoleId)
            .GreaterThan(0);
    }
}
