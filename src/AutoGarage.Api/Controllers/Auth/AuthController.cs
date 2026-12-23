using AutoGarage.Application.Commands.Auth;
using AutoGarage.Application.UseCases.Auth.Login;
using AutoGarage.Communication.Requests.Auth;
using AutoGarage.Communication.Responses.Auth;
using MapsterMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AutoGarage.Api.Controllers.Auth;

[ApiController]
[AllowAnonymous]
[Route("auth")]
public class AuthController : ControllerBase
{
    private readonly IMapper _mapper;

    public AuthController(IMapper mapper)
    {
        _mapper = mapper;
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

        var command = _mapper.Map<LoginCommand>(request);

        var result = await useCase.Handle(command, cancellationToken);

        return Ok(result);
    }
}
