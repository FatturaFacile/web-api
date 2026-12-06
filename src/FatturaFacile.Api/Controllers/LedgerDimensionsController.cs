// <copyright file="LedgerDimensionsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Ledger;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Ledger.Dimensions;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The cost centers and the profit centers of the tenant (Laravel "DimensionController", module "ledger"): the analysis dimensions of
/// the journal lines. A center already used by postings is deactivated, never deleted, so there is no delete.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route(GeneralLedgerModule.Route)]
[Produces("application/json")]
[RequireTenantContext]
public sealed class LedgerDimensionsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const int DefaultPerPage = 200;

    /// <summary>
    /// Lists the cost centers by code ("active" keeps the active or the inactive ones).
    /// </summary>
    /// <param name="active">The active flag filter.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The cost centers.</returns>
    [HttpGet("cost-centers", Name = "general-ledger.cost-centers.index")]
    [ModuleAccess(GeneralLedgerModule.Code)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<DimensionDto>>>(StatusCodes.Status200OK)]
    public Task<IActionResult> IndexCostCenters([FromQuery(Name = "active")] string? active, CancellationToken cancellationToken) =>
        IndexAsync(DimensionKind.CostCenter, active, "general_ledger.messages.cost_centers_retrieved", "Cost centers retrieved successfully", cancellationToken);

    /// <summary>
    /// Creates a cost center; the code is unique in the tenant. Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="body">The cost center fields.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The created cost center.</returns>
    [HttpPost("cost-centers", Name = "general-ledger.cost-centers.store")]
    [ModuleAccess(GeneralLedgerModule.Code, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<DimensionDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> StoreCostCenter([FromBody] JsonElement body, [FromServices] IValidator<SaveDimensionCommand> validator, CancellationToken cancellationToken) =>
        SaveAsync(DimensionKind.CostCenter, id: null, body, validator, "general_ledger.messages.cost_center_created", "Created", cancellationToken);

    /// <summary>
    /// Changes a cost center: only the fields that are sent are changed.
    /// </summary>
    /// <param name="id">The cost center identifier.</param>
    /// <param name="body">The cost center fields.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The updated cost center.</returns>
    [HttpPut("cost-centers/{id:guid}", Name = "general-ledger.cost-centers.update")]
    [ModuleAccess(GeneralLedgerModule.Code, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<DimensionDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> UpdateCostCenter(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<SaveDimensionCommand> validator, CancellationToken cancellationToken) =>
        SaveAsync(DimensionKind.CostCenter, id, body, validator, "general_ledger.messages.cost_center_updated", "Updated", cancellationToken);

    /// <summary>
    /// Lists the profit centers by code ("active" keeps the active or the inactive ones).
    /// </summary>
    /// <param name="active">The active flag filter.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The profit centers.</returns>
    [HttpGet("profit-centers", Name = "general-ledger.profit-centers.index")]
    [ModuleAccess(GeneralLedgerModule.Code)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<DimensionDto>>>(StatusCodes.Status200OK)]
    public Task<IActionResult> IndexProfitCenters([FromQuery(Name = "active")] string? active, CancellationToken cancellationToken) =>
        IndexAsync(DimensionKind.ProfitCenter, active, "general_ledger.messages.profit_centers_retrieved", "Profit centers retrieved successfully", cancellationToken);

    /// <summary>
    /// Creates a profit center; the code is unique in the tenant. Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="body">The profit center fields.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The created profit center.</returns>
    [HttpPost("profit-centers", Name = "general-ledger.profit-centers.store")]
    [ModuleAccess(GeneralLedgerModule.Code, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<DimensionDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> StoreProfitCenter([FromBody] JsonElement body, [FromServices] IValidator<SaveDimensionCommand> validator, CancellationToken cancellationToken) =>
        SaveAsync(DimensionKind.ProfitCenter, id: null, body, validator, "general_ledger.messages.profit_center_created", "Created", cancellationToken);

    /// <summary>
    /// Changes a profit center: only the fields that are sent are changed.
    /// </summary>
    /// <param name="id">The profit center identifier.</param>
    /// <param name="body">The profit center fields.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The updated profit center.</returns>
    [HttpPut("profit-centers/{id:guid}", Name = "general-ledger.profit-centers.update")]
    [ModuleAccess(GeneralLedgerModule.Code, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<DimensionDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> UpdateProfitCenter(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<SaveDimensionCommand> validator, CancellationToken cancellationToken) =>
        SaveAsync(DimensionKind.ProfitCenter, id, body, validator, "general_ledger.messages.profit_center_updated", "Updated", cancellationToken);

    private async Task<IActionResult> IndexAsync(DimensionKind kind, string? active, string messageKey, string fallback, CancellationToken cancellationToken)
    {
        var query = new ListDimensionsQuery(kind, GridRequestReader.Read(Request.Query, DefaultPerPage), QueryFlags.Parse(active));
        var result = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync(messageKey, fallback, cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    private async Task<IActionResult> SaveAsync(
        DimensionKind kind,
        Guid? id,
        JsonElement body,
        IValidator<SaveDimensionCommand> validator,
        string messageKey,
        string fallback,
        CancellationToken cancellationToken)
    {
        var command = await LedgerDimensionPayload.Parse(body, kind).EnsureTypesAsync(id, validator, cancellationToken).ConfigureAwait(false);
        var center = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync(messageKey, fallback, cancellationToken).ConfigureAwait(false);
        return id is null
            ? StatusCode(StatusCodes.Status201Created, ApiResponse.Created(center, message))
            : Ok(ApiResponse.Success(center, message));
    }
}
