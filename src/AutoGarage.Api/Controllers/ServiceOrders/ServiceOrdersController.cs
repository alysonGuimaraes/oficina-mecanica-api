using Microsoft.AspNetCore.Authorization;
using AutoGarage.Api.Authentication;
using AutoGarage.Application.Commands.ServiceOrders;
using AutoGarage.Application.UseCases.ServiceOrders.AddServiceToServiceOrder;
using AutoGarage.Application.UseCases.ServiceOrders.AddMaterialToServiceOrder;
using AutoGarage.Application.UseCases.ServiceOrders.CreateServiceOrder;
using AutoGarage.Application.UseCases.ServiceOrders.DeliverServiceOrder;
using AutoGarage.Application.UseCases.ServiceOrders.DiagnoseServiceOrder;
using AutoGarage.Application.UseCases.ServiceOrders.GetServiceOrderById;
using AutoGarage.Application.UseCases.ServiceOrders.ListServiceOrders;
using AutoGarage.Application.UseCases.ServiceOrders.RemoveMaterialFromServiceOrder;
using AutoGarage.Application.UseCases.ServiceOrders.RemoveServiceFromServiceOrder;
using AutoGarage.Application.UseCases.ServiceOrders.SendServiceOrderBudget;
using AutoGarage.Application.UseCases.ServiceOrders.CancelServiceOrder;
using AutoGarage.Application.UseCases.ServiceOrders.CompleteServiceOrder;
using AutoGarage.Application.UseCases.ServiceOrders.StartServiceOrderExecution;
using AutoGarage.Communication.Requests.ServiceOrders;
using AutoGarage.Communication.Responses.ServiceOrders;
using AutoGarage.Infrastructure.Authentication;
using Microsoft.AspNetCore.Mvc;

namespace AutoGarage.Api.Controllers.ServiceOrders;

[ApiController]
[Route("api/service-orders")]
public class ServiceOrdersController : ControllerBase
{
    [Authorize(Policy = AuthorizationPolicies.Attendant)]
    [HttpPost]
    [ProducesResponseType(typeof(ServiceOrderResponse), StatusCodes.Status201Created)]
    public async Task<ActionResult> Create(
        [FromServices] ICreateServiceOrderUseCase useCase,
        [FromBody] CreateServiceOrderRequest request,
        CancellationToken cancellationToken)
    {
        var command = new CreateServiceOrderCommand(request.CustomerId, request.VehicleId, User.GetEmployeeId());

        var result = await useCase.Handle(command, cancellationToken);

        return Created(string.Empty, result);
    }

    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<ServiceOrderResponse>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<ServiceOrderResponse>>> List(
        [FromQuery] string? status,
        [FromServices] IListServiceOrdersUseCase useCase,
        CancellationToken cancellationToken)
    {
        var result = await useCase.Handle(status, cancellationToken);

        return Ok(result);
    }

    [HttpGet("{id}")]
    [ProducesResponseType(typeof(ServiceOrderDetailResponse), StatusCodes.Status200OK)]
    public async Task<ActionResult<ServiceOrderDetailResponse>> GetById(
        [FromRoute] string id,
        [FromServices] IGetServiceOrderByIdUseCase useCase,
        CancellationToken cancellationToken)
    {
        var result = await useCase.Handle(id, cancellationToken);

        return Ok(result);
    }

    [Authorize(Policy = AuthorizationPolicies.Mechanic)]
    [HttpPost("{id}/diagnosis")]
    [ProducesResponseType(typeof(ServiceOrderResponse), StatusCodes.Status200OK)]
    public async Task<ActionResult<ServiceOrderResponse>> Diagnosis(
        [FromRoute] string id,
        [FromServices] IDiagnoseServiceOrderUseCase useCase,
        CancellationToken cancellationToken)
    {
        var command = new ServiceOrderEmployeeCommand(id, User.GetEmployeeId());

        var result = await useCase.Handle(command, cancellationToken);

        return Ok(result);
    }

    [Authorize(Policy = AuthorizationPolicies.Attendant)]
    [HttpPost("{id}/delivery")]
    [ProducesResponseType(typeof(ServiceOrderResponse), StatusCodes.Status200OK)]
    public async Task<ActionResult<ServiceOrderResponse>> Delivery(
        [FromRoute] string id,
        [FromServices] IDeliverServiceOrderUseCase useCase,
        CancellationToken cancellationToken)
    {
        var command = new ServiceOrderEmployeeCommand(id, User.GetEmployeeId());

        var result = await useCase.Handle(command, cancellationToken);

        return Ok(result);
    }

    [Authorize(Policy = AuthorizationPolicies.Mechanic)]
    [HttpPost("{id}/services")]
    [ProducesResponseType(typeof(ServiceOrderServiceItemResponse), StatusCodes.Status200OK)]
    public async Task<ActionResult<ServiceOrderServiceItemResponse>> AddService(
        [FromRoute] string id,
        [FromBody] AddServiceRequest request,
        [FromServices] IAddServiceToServiceOrderUseCase useCase,
        CancellationToken cancellationToken)
    {
        var command = new AddServiceToServiceOrderCommand(id, request.ServiceId, User.GetEmployeeId());

        var result = await useCase.Handle(command, cancellationToken);

        return Ok(result);
    }

    [Authorize(Policy = AuthorizationPolicies.Mechanic)]
    [HttpPost("{id}/remove-service")]
    [ProducesResponseType(typeof(ServiceOrderServiceItemResponse), StatusCodes.Status200OK)]
    public async Task<ActionResult<ServiceOrderServiceItemResponse>> RemoveService(
        [FromRoute] string id,
        [FromBody] RemoveServiceRequest request,
        [FromServices] IRemoveServiceFromServiceOrderUseCase useCase,
        CancellationToken cancellationToken)
    {
        var command = new RemoveServiceFromServiceOrderCommand(id, request.ItemId, User.GetEmployeeId());

        var result = await useCase.Handle(command, cancellationToken);

        return Ok(result);
    }

    [Authorize(Policy = AuthorizationPolicies.Mechanic)]
    [HttpPost("{id}/materials")]
    [ProducesResponseType(typeof(ServiceOrderMaterialItemResponse), StatusCodes.Status200OK)]
    public async Task<ActionResult<ServiceOrderMaterialItemResponse>> AddMaterial(
        [FromRoute] string id,
        [FromBody] AddMaterialRequest request,
        [FromServices] IAddMaterialToServiceOrderUseCase useCase,
        CancellationToken cancellationToken)
    {
        var command = new AddMaterialToServiceOrderCommand(id, request.MaterialId, request.Quantity, User.GetEmployeeId());

        var result = await useCase.Handle(command, cancellationToken);

        return Ok(result);
    }

    [Authorize(Policy = AuthorizationPolicies.Mechanic)]
    [HttpPost("{id}/remove-material")]
    [ProducesResponseType(typeof(ServiceOrderMaterialItemResponse), StatusCodes.Status200OK)]
    public async Task<ActionResult<ServiceOrderMaterialItemResponse>> RemoveMaterial(
        [FromRoute] string id,
        [FromBody] RemoveMaterialRequest request,
        [FromServices] IRemoveMaterialFromServiceOrderUseCase useCase,
        CancellationToken cancellationToken)
    {
        var command = new RemoveMaterialFromServiceOrderCommand(id, request.ItemId, User.GetEmployeeId());

        var result = await useCase.Handle(command, cancellationToken);

        return Ok(result);
    }

    [Authorize(Policy = AuthorizationPolicies.Mechanic)]
    [HttpPost("{id}/budget")]
    [ProducesResponseType(typeof(ServiceOrderResponse), StatusCodes.Status200OK)]
    public async Task<ActionResult<ServiceOrderResponse>> Budget(
        [FromRoute] string id,
        [FromServices] ISendServiceOrderBudgetUseCase useCase,
        CancellationToken cancellationToken)
    {
        var command = new ServiceOrderEmployeeCommand(id, User.GetEmployeeId());

        var result = await useCase.Handle(command, cancellationToken);

        return Ok(result);
    }

    [Authorize(Policy = AuthorizationPolicies.Mechanic)]
    [HttpPost("{id}/in-execution")]
    [ProducesResponseType(typeof(ServiceOrderResponse), StatusCodes.Status200OK)]
    public async Task<ActionResult<ServiceOrderResponse>> InExecution(
        [FromRoute] string id,
        [FromServices] IStartServiceOrderExecutionUseCase useCase,
        CancellationToken cancellationToken)
    {
        var command = new ServiceOrderEmployeeCommand(id, User.GetEmployeeId());

        var result = await useCase.Handle(command, cancellationToken);

        return Ok(result);
    }

    [Authorize(Policy = AuthorizationPolicies.Mechanic)]
    [HttpPost("{id}/completion")]
    [ProducesResponseType(typeof(ServiceOrderResponse), StatusCodes.Status200OK)]
    public async Task<ActionResult<ServiceOrderResponse>> Completion(
        [FromRoute] string id,
        [FromBody] CompleteServiceOrderRequest request,
        [FromServices] ICompleteServiceOrderUseCase useCase,
        CancellationToken cancellationToken)
    {
        var command = new CompleteServiceOrderCommand(id, request.Observation, User.GetEmployeeId());

        var result = await useCase.Handle(command, cancellationToken);

        return Ok(result);
    }

    [Authorize(Policy = AuthorizationPolicies.Attendant)]
    [HttpPost("{id}/cancellation")]
    [ProducesResponseType(typeof(ServiceOrderResponse), StatusCodes.Status200OK)]
    public async Task<ActionResult<ServiceOrderResponse>> Cancellation(
        [FromRoute] string id,
        [FromBody] CancelServiceOrderRequest request,
        [FromServices] ICancelServiceOrderUseCase useCase,
        CancellationToken cancellationToken)
    {
        var command = new CancelServiceOrderCommand(id, request.Reason, User.GetEmployeeId());

        var result = await useCase.Handle(command, cancellationToken);

        return Ok(result);
    }
}
