using Base.API.Responses;
using Base.Application.Features.Authentication.DTOs.Requests;
using Base.Application.Features.Authentication.DTOs.Responses;
using Base.Application.Features.Authentication.Interfaces;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Net.Mime;
namespace Base.API.Controllers.Authentication;

[ApiController]
[Route("api/auth")]
[Produces(MediaTypeNames.Application.Json)]
[Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
public sealed class AuthController(
    IAuthService authService,
    ResponseMapper responseMapper)
    : ControllerBase
{
    [HttpPost("register/internal")]
    [AllowAnonymous]
    public async Task<ApiResponse<AuthResponse>> RegisterInternal(
        [FromForm] RegisterInternalRequest request,
        CancellationToken ct)
    {
        var result = await authService.RegisterInternalAsync(request, ct);

        return responseMapper.Map(result);
    }

    [HttpPost("register/external")]
    [AllowAnonymous]
    public async Task<ApiResponse<AuthResponse>> RegisterExternal(
        [FromBody] RegisterExternalRequest request,
        CancellationToken ct)
    {
        var result = await authService.RegisterExternalAsync(request, ct);

        return responseMapper.Map(result);
    }
}
