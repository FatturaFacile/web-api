// <copyright file="ManufacturingProductionOrdersController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.ProductionMasterData;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.ProductionOrders;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace FatturaFacile.Api.Controllers;

/// <summary>The production orders, module "manufacturing".</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/manufacturing/production-orders")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class ManufacturingProductionOrdersController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = "manufacturing";

    /// <summary>Lists the production orders.</summary>
    /// <param name="status">The status.</param>
    /// <param name="itemId">The produced item.</param>
    /// <param name="search">A part of the order number, item code or name.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet(Name = "manufacturing.production_orders.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<ProductionOrderDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Index([FromQuery(Name = "status")] string? status, [FromQuery(Name = "mfg_item_id")] string? itemId, [FromQuery(Name = "search")] string? search, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListProductionOrdersQuery(GridRequestReader.Read(Request.Query), status, itemId, search), cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("manufacturingApi.message.production_orders", "Production orders", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    /// <summary>Plans a production order.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost(Name = "manufacturing.production_orders.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ProductionOrderDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Store([FromBody] JsonElement body, [FromServices] IValidator<CreateProductionOrderCommand> validator, CancellationToken cancellationToken)
    {
        var command = await ProductionOrderPayload.OrderAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return await CreatedAsync(result, "manufacturingApi.message.production_order_saved", "Production order saved", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Reads a production order with its lines and operations.</summary>
    /// <param name="id">The order.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("{id:guid}", Name = "manufacturing.production_orders.show")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<ProductionOrderDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetProductionOrderQuery(id), cancellationToken).ConfigureAwait(false);
        return await SuccessAsync(result, "manufacturingApi.message.production_order", "Production order", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Moves the planned dates.</summary>
    /// <param name="id">The order.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("{id:guid}/reschedule", Name = "manufacturing.production_orders.reschedule")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ProductionOrderDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Reschedule(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<RescheduleProductionOrderCommand> validator, CancellationToken cancellationToken)
    {
        var command = await ProductionOrderPayload.ScheduleAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return await SuccessAsync(result, "manufacturingApi.message.production_order_saved", "Production order saved", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Releases a planned order.</summary>
    /// <param name="id">The order.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("{id:guid}/release", Name = "manufacturing.production_orders.release")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ProductionOrderDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Release(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ReleaseProductionOrderCommand(id), cancellationToken).ConfigureAwait(false);
        return await SuccessAsync(result, "manufacturingApi.message.production_order_released", "Production order released", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Starts a released order.</summary>
    /// <param name="id">The order.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("{id:guid}/start", Name = "manufacturing.production_orders.start")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ProductionOrderDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Start(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new StartProductionOrderCommand(id), cancellationToken).ConfigureAwait(false);
        return await SuccessAsync(result, "manufacturingApi.message.production_order_saved", "Production order saved", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Completes an order technically.</summary>
    /// <param name="id">The order.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("{id:guid}/complete", Name = "manufacturing.production_orders.complete")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ProductionOrderDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Complete(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new CompleteProductionOrderCommand(id), cancellationToken).ConfigureAwait(false);
        return await SuccessAsync(result, "manufacturingApi.message.production_order_completed", "Production order completed", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Closes a completed order and settles its variances (managers only).</summary>
    /// <param name="id">The order.</param>
    /// <param name="body">The optional posting date.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("{id:guid}/close", Name = "manufacturing.production_orders.close")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ProductionOrderDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Close(Guid id, [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] JsonElement? body, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(ProductionOrderPayload.Closing(id, body), cancellationToken).ConfigureAwait(false);
        return await SuccessAsync(result, "manufacturingApi.message.production_order_closed", "Production order closed", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Cancels an order that moved nothing.</summary>
    /// <param name="id">The order.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("{id:guid}/cancel", Name = "manufacturing.production_orders.cancel")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ProductionOrderDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Cancel(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<CancelProductionOrderCommand> validator, CancellationToken cancellationToken)
    {
        var command = await ProductionOrderPayload.CancellationAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return await SuccessAsync(result, "manufacturingApi.message.production_order_cancelled", "Production order cancelled", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Issues components to an order.</summary>
    /// <param name="id">The order.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("{id:guid}/issues", Name = "manufacturing.production_orders.issues")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<MaterialMovementDto>>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Issue(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<IssueMaterialsCommand> validator, CancellationToken cancellationToken)
    {
        var command = await ProductionOrderPayload.IssueAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return await CreatedAsync(result, "manufacturingApi.message.materials_issued", "Components issued", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Confirms an operation; a replayed posting uuid returns the original with 200.</summary>
    /// <param name="id">The order.</param>
    /// <param name="operationId">The order operation.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("{id:guid}/operations/{operationId:guid}/confirmations", Name = "manufacturing.production_orders.confirmations")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<OperationConfirmationDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType<ApiResponse<OperationConfirmationDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Confirm(Guid id, Guid operationId, [FromBody] JsonElement body, [FromServices] IValidator<ConfirmOperationCommand> validator, CancellationToken cancellationToken)
    {
        var command = await ProductionOrderPayload.ConfirmationAsync((id, operationId), body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return result.Created
            ? await CreatedAsync(result.Confirmation, "manufacturingApi.message.operation_confirmed", "Operation confirmed", cancellationToken).ConfigureAwait(false)
            : await SuccessAsync(result.Confirmation, "manufacturingApi.message.operation_confirmed", "Operation confirmed", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Receives output into stock.</summary>
    /// <param name="id">The order.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("{id:guid}/receipts", Name = "manufacturing.production_orders.receipts")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<MaterialMovementDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Receive(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<ReceiveOutputCommand> validator, CancellationToken cancellationToken)
    {
        var command = await ProductionOrderPayload.ReceiptAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return await CreatedAsync(result, "manufacturingApi.message.output_received", "Output received", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>The GS1-128 label of the output lot.</summary>
    /// <param name="id">The order.</param>
    /// <param name="format">svg or png.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("{id:guid}/output-label", Name = "manufacturing.production_orders.output_label")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<OutputLabelDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> OutputLabel(Guid id, [FromQuery(Name = "format")] string? format, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetOutputLabelQuery(id, format), cancellationToken).ConfigureAwait(false);
        return await SuccessAsync(result, "manufacturingApi.message.output_label", "Output label", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Material movements and confirmations of an order.</summary>
    /// <param name="id">The order.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("{id:guid}/transactions", Name = "manufacturing.production_orders.transactions")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<ProductionTransactionsDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Transactions(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListProductionTransactionsQuery(id), cancellationToken).ConfigureAwait(false);
        return await SuccessAsync(result, "manufacturingApi.message.transactions", "Production order transactions", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Standard against actual cost of an order.</summary>
    /// <param name="id">The order.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("{id:guid}/cost-rollup", Name = "manufacturing.production_orders.cost_rollup")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<ProductionCostReportDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> CostRollup(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetProductionCostReportQuery(id), cancellationToken).ConfigureAwait(false);
        return await SuccessAsync(result, "manufacturingApi.message.cost_report", "Production order cost report", cancellationToken).ConfigureAwait(false);
    }

    private async Task<IActionResult> SuccessAsync<T>(T result, string key, string fallback, CancellationToken cancellationToken)
    {
        var message = await messages.TranslateAsync(key, fallback, cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    private async Task<IActionResult> CreatedAsync<T>(T result, string key, string fallback, CancellationToken cancellationToken)
    {
        var message = await messages.TranslateAsync(key, fallback, cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result, message));
    }
}
