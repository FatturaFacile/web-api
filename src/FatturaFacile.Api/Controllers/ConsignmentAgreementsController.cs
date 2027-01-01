// <copyright file="ConsignmentAgreementsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.ConsignmentStock;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.ConsignmentStock;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The consignment, approval and loan agreements and their goods movements, module "consignment_stock".
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/consignment-stock/agreements")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class ConsignmentAgreementsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = ConsignmentStockController.Module;

    /// <summary>Lists the agreements.</summary>
    /// <param name="direction">Direction filter.</param>
    /// <param name="status">Status filter.</param>
    /// <param name="partnerId">Partner filter.</param>
    /// <param name="page">The page, from 1.</param>
    /// <param name="perPage">The page size, at most 100.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpGet("", Name = "consignment-stock.agreements.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<ConsignmentAgreementDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Index(
        [FromQuery] string? direction,
        [FromQuery] string? status,
        [FromQuery(Name = "partner_id")] Guid? partnerId,
        [FromQuery] string? page,
        [FromQuery(Name = "per_page")] string? perPage,
        CancellationToken cancellationToken)
    {
        var query = new ListConsignmentAgreementsQuery(direction, status, partnerId, ConsignmentStockController.PageOf(page), ConsignmentStockController.SizeOf(perPage));
        return Ok(ApiResponse.Paged(await mediator.Send(query, cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>One agreement.</summary>
    /// <param name="id">The agreement.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpGet("{id:guid}", Name = "consignment-stock.agreements.show")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<ConsignmentAgreementDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken) =>
        Ok(ApiResponse.Success(await mediator.Send(new GetConsignmentAgreementQuery(id), cancellationToken).ConfigureAwait(false)));

    /// <summary>Creates an agreement. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpPost("", Name = "consignment-stock.agreements.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ConsignmentAgreementDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Store(
        [FromBody] JsonElement body,
        [FromServices] IValidator<SaveConsignmentAgreementCommand> validator,
        CancellationToken cancellationToken)
    {
        var command = await ConsignmentStockPayload.AgreementAsync(id: null, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return await CreatedAsync(result, "agreement_saved", "Agreement saved.", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Changes an agreement.</summary>
    /// <param name="id">The agreement.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpPut("{id:guid}", Name = "consignment-stock.agreements.update")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ConsignmentAgreementDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Update(
        Guid id,
        [FromBody] JsonElement body,
        [FromServices] IValidator<SaveConsignmentAgreementCommand> validator,
        CancellationToken cancellationToken)
    {
        var command = await ConsignmentStockPayload.AgreementAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, await MessageAsync("agreement_saved", "Agreement saved.", cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>Deletes an agreement that has no lot positions.</summary>
    /// <param name="id">The agreement.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpDelete("{id:guid}", Name = "consignment-stock.agreements.destroy")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<bool>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Destroy(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new DeleteConsignmentAgreementCommand(id), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, await MessageAsync("agreement_deleted", "Agreement deleted.", cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>Sends goods to the warehouse of the partner. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="id">The agreement.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpPost("{id:guid}/dispatch", Name = "consignment-stock.agreements.dispatch")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ConsignmentMovementResultDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Dispatch(
        Guid id,
        [FromBody] JsonElement body,
        [FromServices] IValidator<DispatchConsignmentCommand> validator,
        CancellationToken cancellationToken)
    {
        var command = await ConsignmentStockPayload.DispatchAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return await CreatedAsync(result, "dispatched", "Goods dispatched.", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Gives unsold or unapproved goods back with a return delivery note.</summary>
    /// <param name="id">The agreement.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpPost("{id:guid}/returns", Name = "consignment-stock.agreements.returns")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ConsignmentMovementResultDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Returns(
        Guid id,
        [FromBody] JsonElement body,
        [FromServices] IValidator<ReturnConsignmentCommand> validator,
        CancellationToken cancellationToken)
    {
        var command = await ConsignmentStockPayload.ReturnAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return await CreatedAsync(result, "returned", "Goods returned.", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Restocks: a new dispatch, or a purchase order for an inbound agreement.</summary>
    /// <param name="id">The agreement.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpPost("{id:guid}/replenish", Name = "consignment-stock.agreements.replenish")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ConsignmentReplenishResultDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Replenish(
        Guid id,
        [FromBody] JsonElement body,
        [FromServices] IValidator<ReplenishConsignmentCommand> validator,
        CancellationToken cancellationToken)
    {
        var command = await ConsignmentStockPayload.ReplenishAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return await CreatedAsync(result, "replenished", "Restock prepared.", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Allocates a consumption to the original delivery notes without posting it.</summary>
    /// <param name="id">The agreement.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpPost("{id:guid}/consumption/preview", Name = "consignment-stock.consumption.preview")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<ConsignmentConsumptionResultDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Preview(
        Guid id,
        [FromBody] JsonElement body,
        [FromServices] IValidator<DeclareConsumptionCommand> validator,
        CancellationToken cancellationToken)
    {
        var command = await ConsignmentStockPayload.ConsumptionAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(new PreviewConsumptionQuery(command), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, await MessageAsync("previewed", "Allocation preview.", cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>Declares a consumption and generates the invoice or purchase order. Send an "Idempotency-Key" header.</summary>
    /// <param name="id">The agreement.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpPost("{id:guid}/consumption", Name = "consignment-stock.consumption.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ConsignmentConsumptionResultDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Consume(
        Guid id,
        [FromBody] JsonElement body,
        [FromServices] IValidator<DeclareConsumptionCommand> validator,
        CancellationToken cancellationToken)
    {
        var command = await ConsignmentStockPayload.ConsumptionAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return await CreatedAsync(result, "consumption_posted", "Consumption declared.", cancellationToken).ConfigureAwait(false);
    }

    private Task<string> MessageAsync(string key, string english, CancellationToken cancellationToken) =>
        messages.TranslateAsync("CONSIGNMENT.MSG." + key, english, cancellationToken);

    private async Task<IActionResult> CreatedAsync<T>(T result, string key, string english, CancellationToken cancellationToken) =>
        StatusCode(StatusCodes.Status201Created, ApiResponse.Success(result, await MessageAsync(key, english, cancellationToken).ConfigureAwait(false)));
}
