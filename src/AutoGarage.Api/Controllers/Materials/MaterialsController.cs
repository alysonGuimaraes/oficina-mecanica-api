using Microsoft.AspNetCore.Authorization;
using AutoGarage.Api.Authentication;
using AutoGarage.Application.Commands.Materials;
using AutoGarage.Application.UseCases.Materials.CreateMaterial;
using AutoGarage.Application.UseCases.Materials.GetMaterialById;
using AutoGarage.Application.UseCases.Materials.ListLowStockMaterials;
using AutoGarage.Application.UseCases.Materials.ListMaterials;
using AutoGarage.Application.UseCases.Materials.UpdateMaterial;
using AutoGarage.Application.UseCases.Materials.StockEntry;
using AutoGarage.Application.UseCases.Materials.ListMaterialTransactions;
using AutoGarage.Application.UseCases.Materials.StockOut;
using AutoGarage.Application.UseCases.Materials.UpdateMaterialStatus;
using AutoGarage.Communication.Requests.Materials;
using AutoGarage.Communication.Responses.Materials;
using MapsterMapper;
using Microsoft.AspNetCore.Mvc;

namespace AutoGarage.Api.Controllers.Materials;

[ApiController]
[Route("api/materials")]
public class MaterialsController : ControllerBase
{
    private readonly IMapper _mapper;

    public MaterialsController(IMapper mapper)
    {
        _mapper = mapper;
    }

    [Authorize(Policy = AuthorizationPolicies.Attendant)]
    [HttpPost]
    [ProducesResponseType(typeof(MaterialResponse), StatusCodes.Status201Created)]
    public async Task<ActionResult> Create(
        [FromServices] ICreateMaterialUseCase useCase,
        [FromBody] CreateMaterialRequest request,
        CancellationToken cancellationToken)
    {
        var command = _mapper.Map<CreateMaterialCommand>(request);

        var result = await useCase.Handle(command, cancellationToken);

        return Created(string.Empty, result);
    }

    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<MaterialResponse>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<MaterialResponse>>> List(
        [FromQuery] string? status,
        [FromServices] IListMaterialsUseCase useCase,
        CancellationToken cancellationToken)
    {
        var result = await useCase.Handle(status, cancellationToken);

        return Ok(result);
    }

    [HttpGet("low-stock")]
    [ProducesResponseType(typeof(IReadOnlyList<MaterialResponse>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<MaterialResponse>>> ListLowStock(
        [FromQuery] string? status,
        [FromServices] IListLowStockMaterialsUseCase useCase,
        CancellationToken cancellationToken)
    {
        var result = await useCase.Handle(status, cancellationToken);

        return Ok(result);
    }

    [HttpGet("{id}")]
    [ProducesResponseType(typeof(MaterialResponse), StatusCodes.Status200OK)]
    public async Task<ActionResult<MaterialResponse>> GetById(
        [FromRoute] string id,
        [FromServices] IGetMaterialByIdUseCase useCase,
        CancellationToken cancellationToken)
    {
        var result = await useCase.Handle(id, cancellationToken);

        return Ok(result);
    }

    [Authorize(Policy = AuthorizationPolicies.Attendant)]
    [HttpPut("{id}")]
    [ProducesResponseType(typeof(MaterialResponse), StatusCodes.Status200OK)]
    public async Task<ActionResult<MaterialResponse>> Update(
        [FromRoute] string id,
        [FromBody] UpdateMaterialRequest request,
        [FromServices] IUpdateMaterialUseCase useCase,
        CancellationToken cancellationToken)
    {
        var command = new UpdateMaterialCommand(id, request.Name, request.Description, request.Price, request.StockMinimum);

        var result = await useCase.Handle(command, cancellationToken);

        return Ok(result);
    }

    [Authorize(Policy = AuthorizationPolicies.Attendant)]
    [HttpPatch("{id}/status")]
    [ProducesResponseType(typeof(MaterialResponse), StatusCodes.Status200OK)]
    public async Task<ActionResult<MaterialResponse>> UpdateStatus(
        [FromRoute] string id,
        [FromBody] UpdateMaterialStatusRequest request,
        [FromServices] IUpdateMaterialStatusUseCase useCase,
        CancellationToken cancellationToken)
    {
        var command = new UpdateMaterialStatusCommand(id, request.Status);

        var result = await useCase.Handle(command, cancellationToken);

        return Ok(result);
    }

    [Authorize(Policy = AuthorizationPolicies.Mechanic)]
    [HttpPost("{id}/stock-entry")]
    [ProducesResponseType(typeof(MaterialResponse), StatusCodes.Status200OK)]
    public async Task<ActionResult<MaterialResponse>> StockEntry(
        [FromRoute] string id,
        [FromBody] StockEntryRequest request,
        [FromServices] IStockEntryUseCase useCase,
        CancellationToken cancellationToken)
    {
        var command = new StockEntryCommand(id, request.Quantity);

        var result = await useCase.Handle(command, cancellationToken);

        return Ok(result);
    }

    [Authorize(Policy = AuthorizationPolicies.Mechanic)]
    [HttpPost("{id}/stock-out")]
    [ProducesResponseType(typeof(MaterialResponse), StatusCodes.Status200OK)]
    public async Task<ActionResult<MaterialResponse>> StockOut(
        [FromRoute] string id,
        [FromBody] StockOutRequest request,
        [FromServices] IStockOutUseCase useCase,
        CancellationToken cancellationToken)
    {
        var command = new StockOutCommand(id, request.Quantity);

        var result = await useCase.Handle(command, cancellationToken);

        return Ok(result);
    }

    [HttpGet("{id}/transactions")]
    [ProducesResponseType(typeof(IReadOnlyList<MaterialTransactionResponse>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<MaterialTransactionResponse>>> ListTransactions(
        [FromRoute] string id,
        [FromQuery] string? type,
        [FromServices] IListMaterialTransactionsUseCase useCase,
        CancellationToken cancellationToken)
    {
        var result = await useCase.Handle(id, type, cancellationToken);

        return Ok(result);
    }
}
