// <copyright file="BondedMrnLotsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.BondedWarehouses;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.BondedWarehouses;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The bonded stock per MRN, its discharges and the proposals coming from accepted import declarations.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/bonded-warehouses")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class BondedMrnLotsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = BondedWarehousesController.Module;

    /// <summary>Lists the bonded lots.</summary>
    /// <param name="filter">The filters and the page.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpGet("mrn-lots", Name = "bonded-warehouses.mrn-lots.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<MrnLotDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public Task<IActionResult> Index([FromQuery] BondedMrnLotFilter filter, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(filter);
        return IndexAsync(filter, cancellationToken);
    }

    /// <summary>One lot with its discharges.</summary>
    /// <param name="id">The lot.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpGet("mrn-lots/{id:guid}", Name = "bonded-warehouses.mrn-lots.show")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<MrnLotDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken) =>
        Ok(ApiResponse.Success(await mediator.Send(new GetMrnLotQuery(id), cancellationToken).ConfigureAwait(false)));

    /// <summary>Registers goods under an MRN and engages the guarantee. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpPost("mrn-lots", Name = "bonded-warehouses.mrn-lots.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<MrnLotDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Store(
        [FromBody] JsonElement body,
        [FromServices] IValidator<RegisterMrnLotCommand> validator,
        CancellationToken cancellationToken)
    {
        var command = await BondedWarehousesPayload.LotAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("bondedWarehouses.message.mrnRegistered", "The entry under the MRN was registered and the guarantee engaged.", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Success(result, message));
    }

    /// <summary>Simulates a discharge without writing.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpPost("mrn-lots/discharge/simulate", Name = "bonded-warehouses.mrn-lots.discharge.simulate")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<DischargeResultDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Simulate(
        [FromBody] JsonElement body,
        [FromServices] IValidator<DischargeMrnLotsCommand> validator,
        CancellationToken cancellationToken)
    {
        var command = await BondedWarehousesPayload.DischargeAsync(simulate: true, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("bondedWarehouses.message.dischargeSimulated", "Discharge simulated: nothing was recorded.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Discharges bonded stock and releases the guarantee share. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpPost("mrn-lots/discharge", Name = "bonded-warehouses.mrn-lots.discharge")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<DischargeResultDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Discharge(
        [FromBody] JsonElement body,
        [FromServices] IValidator<DischargeMrnLotsCommand> validator,
        CancellationToken cancellationToken)
    {
        var command = await BondedWarehousesPayload.DischargeAsync(simulate: false, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("bondedWarehouses.message.dischargeExecuted", "The discharge was recorded and the guarantee share released.", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Success(result, message));
    }

    /// <summary>Lists the MRN lot proposals.</summary>
    /// <param name="status">Status filter.</param>
    /// <param name="mrn">MRN filter.</param>
    /// <param name="page">The page, from 1.</param>
    /// <param name="perPage">The page size, at most 100.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpGet("mrn-proposals", Name = "bonded-warehouses.mrn-proposals.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<MrnLotProposalDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Proposals(
        [FromQuery] string? status,
        [FromQuery] string? mrn,
        [FromQuery] string? page,
        [FromQuery(Name = "per_page")] string? perPage,
        CancellationToken cancellationToken)
    {
        var query = new ListMrnProposalsQuery(status, mrn, BondedWarehousesQuery.Page(page), BondedWarehousesQuery.PerPage(perPage));
        return Ok(ApiResponse.Paged(await mediator.Send(query, cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>Confirms a proposal: registers the lot and engages the guarantee. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="id">The proposal.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpPost("mrn-proposals/{id:guid}/confirm", Name = "bonded-warehouses.mrn-proposals.confirm")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ConfirmedMrnLotDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Confirm(
        Guid id,
        [FromBody] JsonElement body,
        [FromServices] IValidator<ConfirmMrnProposalCommand> validator,
        CancellationToken cancellationToken)
    {
        var command = await BondedWarehousesPayload.ConfirmAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("bondedWarehouses.message.mrnRegistered", "The entry under the MRN was registered and the guarantee engaged.", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Success(result, message));
    }

    /// <summary>Rejects a proposal.</summary>
    /// <param name="id">The proposal.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpPost("mrn-proposals/{id:guid}/reject", Name = "bonded-warehouses.mrn-proposals.reject")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<MrnLotProposalDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Reject(
        Guid id,
        [FromBody] JsonElement body,
        [FromServices] IValidator<RejectMrnProposalCommand> validator,
        CancellationToken cancellationToken)
    {
        var command = await BondedWarehousesPayload.RejectAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("bondedWarehouses.message.proposalRejected", "The MRN lot proposal was rejected.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    private async Task<IActionResult> IndexAsync(BondedMrnLotFilter filter, CancellationToken cancellationToken)
    {
        var query = new ListMrnLotsQuery(
            filter.Mrn,
            filter.Taric,
            filter.Origin,
            filter.Status,
            filter.AuthorizationId,
            filter.ProductId,
            filter.DeclarationType,
            filter.RegimeType,
            BondedWarehousesQuery.Flag(filter.HasBalance) ?? false,
            BondedWarehousesQuery.Page(filter.Page),
            BondedWarehousesQuery.PerPage(filter.PerPage));
        return Ok(ApiResponse.Paged(await mediator.Send(query, cancellationToken).ConfigureAwait(false)));
    }
}
