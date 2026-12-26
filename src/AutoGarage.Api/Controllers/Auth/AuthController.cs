using AutoGarage.Application.Commands.Auth;
using AutoGarage.Application.UseCases.Auth.Login;
using AutoGarage.Communication.Requests.Auth;
using AutoGarage.Communication.Responses.Auth;
using MapsterMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;

namespace AutoGarage.Api.Controllers.Auth;

[ApiController]
[AllowAnonymous]
[Route("auth")]
public class AuthController : ControllerBase
{
    private readonly IMapper _mapper;
    private readonly bool _apiLoginEnabled;

    public AuthController(IMapper mapper, IConfiguration configuration)
    {
        _mapper = mapper;
        // Off by default: the employee login lives in the auth_employee function. The code stays in place and
        // can be turned back on with Settings:Auth:ApiLoginEnabled=true.
        _apiLoginEnabled = configuration.GetValue<bool>("Settings:Auth:ApiLoginEnabled");
    }

    // Deprecated: employee login moves to the authentication function (auth_employee). This endpoint keeps
    // working during the transition and is removed after the function is live and the clients have moved.
    [HttpPost("login")]
    [ProducesResponseType(typeof(LoginResponse), StatusCodes.Status200OK)]
    public async Task<ActionResult<LoginResponse>> Login(
        [FromBody] LoginRequest request,
        [FromServices] ILoginUseCase useCase,
        CancellationToken cancellationToken)
    {
        Response.Headers["Deprecation"] = "true";

        if (!_apiLoginEnabled)
        {
            return StatusCode(StatusCodes.Status410Gone, new
            {
                error = "login_moved",
                detail = "Employee login moved to the authentication function (auth_employee)."
            });
        }

        var command = _mapper.Map<LoginCommand>(request);

        var result = await useCase.Handle(command, cancellationToken);

        return Ok(result);
    }
}
