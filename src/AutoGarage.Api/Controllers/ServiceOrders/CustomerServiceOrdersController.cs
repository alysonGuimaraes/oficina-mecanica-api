using AutoGarage.Api.Authentication;
using AutoGarage.Application.Commands.ServiceOrders;
using AutoGarage.Application.UseCases.ServiceOrders.ListCustomerServiceOrders;
using AutoGarage.Application.UseCases.ServiceOrders.CustomerServiceOrderApproval;
using AutoGarage.Communication.Requests.ServiceOrders;
using AutoGarage.Communication.Responses.ServiceOrders;
using AutoGarage.Infrastructure.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AutoGarage.Api.Controllers.ServiceOrders;

[ApiController]
[Authorize(Policy = JwtAuthenticationSetup.CustomerPolicy)]
[Route("customer/service-orders")]
public class CustomerServiceOrdersController : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<ServiceOrderResponse>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<ServiceOrderResponse>>> List(
        [FromServices] IListCustomerServiceOrdersUseCase useCase,
        CancellationToken cancellationToken)
    {
        var result = await useCase.Handle(User.GetCustomerId(), cancellationToken);

        return Ok(result);
    }

    [HttpPost("{id}/approval")]
    [ProducesResponseType(typeof(ServiceOrderApprovalResponse), StatusCodes.Status200OK)]
    public async Task<ActionResult<ServiceOrderApprovalResponse>> Approval(
        [FromRoute] string id,
        [FromBody] CustomerServiceOrderApprovalRequest request,
        [FromServices] ICustomerServiceOrderApprovalUseCase useCase,
        CancellationToken cancellationToken)
    {
        var command = new CustomerServiceOrderApprovalCommand(id, request.Approved, User.GetCustomerId());

        var result = await useCase.Handle(command, cancellationToken);

        return Ok(result);
    }
}
