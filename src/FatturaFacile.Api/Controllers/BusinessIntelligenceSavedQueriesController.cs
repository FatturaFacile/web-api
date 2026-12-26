// <copyright file="BusinessIntelligenceSavedQueriesController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.BusinessIntelligence;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Api.TransferPricing;
using FatturaFacile.Application.BusinessIntelligence;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>Saved queries and the explorer.</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route(BusinessIntelligenceRoutes.Root)]
[Produces("application/json")]
[RequireTenantContext]
public sealed class BusinessIntelligenceSavedQueriesController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>Lists the saved queries.</summary>
    /// <param name="dataset">An optional dataset.</param>
    /// <param name="search">An optional part of the name.</param>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>The answer.</returns>
    [HttpGet("saved-queries", Name = "business-intelligence.saved-queries.index")]
    [ModuleAccess(BusinessIntelligenceRoutes.Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<SavedQueryDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Index([FromQuery] string? dataset, [FromQuery] string? search, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListSavedQueriesQuery(GridRequestReader.Read(Request.Query), dataset, search), cancellationToken).ConfigureAwait(false);
        return result.IsValues
            ? Ok(ApiResponse.Values(result.Values!))
            : Ok(ApiResponse.Paged(result.Page!, await MessageAsync("queriesListed", "Saved queries retrieved", cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>Saves a query.</summary>
    /// <param name="body">The query.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>The answer.</returns>
    [HttpPost("saved-queries", Name = "business-intelligence.saved-queries.store")]
    [ModuleAccess(BusinessIntelligenceRoutes.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<SavedQueryDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> Store([FromBody] JsonElement body, [FromServices] IValidator<CreateSavedQueryCommand> validator, CancellationToken cancellationToken)
    {
        var command = await SavedQueryPayload.ReadCreateAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await MessageAsync("queryCreated", "Query saved", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result, message));
    }

    /// <summary>Reads a saved query.</summary>
    /// <param name="id">The identifier.</param>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>The answer.</returns>
    [HttpGet("saved-queries/{id:guid}", Name = "business-intelligence.saved-queries.show")]
    [ModuleAccess(BusinessIntelligenceRoutes.Module)]
    [ProducesResponseType<ApiResponse<SavedQueryDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetSavedQueryQuery(id), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, await MessageAsync("queryLoaded", "Saved query retrieved", cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>Changes a saved query.</summary>
    /// <param name="id">The identifier.</param>
    /// <param name="body">The changes.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>The answer.</returns>
    [HttpPut("saved-queries/{id:guid}", Name = "business-intelligence.saved-queries.update")]
    [ModuleAccess(BusinessIntelligenceRoutes.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<SavedQueryDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> Update(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<UpdateSavedQueryCommand> validator, CancellationToken cancellationToken)
    {
        var command = await SavedQueryPayload.ReadUpdateAsync(body, id, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, await MessageAsync("queryUpdated", "Saved query updated", cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>Deletes a saved query.</summary>
    /// <param name="id">The identifier.</param>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>No content.</returns>
    [HttpDelete("saved-queries/{id:guid}", Name = "business-intelligence.saved-queries.destroy")]
    [ModuleAccess(BusinessIntelligenceRoutes.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> Destroy(Guid id, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new DeleteSavedQueryCommand(id), cancellationToken).ConfigureAwait(false);
        return NoContent();
    }

    /// <summary>Runs a saved query.</summary>
    /// <param name="id">The identifier.</param>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>The answer.</returns>
    [HttpGet("saved-queries/{id:guid}/run", Name = "business-intelligence.saved-queries.run")]
    [ModuleAccess(BusinessIntelligenceRoutes.Module)]
    [ProducesResponseType<ApiResponse<BiQueryOutcomeDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Run(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new RunSavedQueryQuery(id), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, await MessageAsync("queryRun", "Query executed", cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>Runs a query without saving it.</summary>
    /// <param name="body">The query.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>The answer.</returns>
    [HttpPost("explorer/run", Name = "business-intelligence.explorer.run")]
    [ModuleAccess(BusinessIntelligenceRoutes.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<BiQueryOutcomeDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> Explore([FromBody] JsonElement body, [FromServices] IValidator<RunExplorerQuery> validator, CancellationToken cancellationToken)
    {
        var query = await SavedQueryPayload.ReadExplorerAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, await MessageAsync("queryRun", "Query executed", cancellationToken).ConfigureAwait(false)));
    }

    private Task<string> MessageAsync(string key, string fallback, CancellationToken cancellationToken) =>
        messages.TranslateAsync(BusinessIntelligenceRoutes.Messages + key, fallback, cancellationToken);
}
