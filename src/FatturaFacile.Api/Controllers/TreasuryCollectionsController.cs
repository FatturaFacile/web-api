// <copyright file="TreasuryCollectionsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Api.Treasury;
using FatturaFacile.Application.Responses;
using FatturaFacile.Application.Treasury.Collections;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>The expected collections and their dunning, module "treasury" (Laravel "ReceivableCollectionController").</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/treasury/collections")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class TreasuryCollectionsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>The module that guards the endpoints.</summary>
    public const string Module = TreasuryMovementsController.Module;

    /// <summary>Lists the collections.</summary>
    /// <param name="status">The status.</param>
    /// <param name="customerId">The customer.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A page of collections.</returns>
    [HttpGet(Name = "treasury.collections.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<ReceivableCollectionDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Index([FromQuery(Name = "status")] string? status, [FromQuery(Name = "customer_id")] Guid? customerId, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListReceivableCollectionsQuery(GridRequestReader.Read(Request.Query), status, customerId), cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("treasury.messages.collections_retrieved", "Collections", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    /// <summary>Gives the open receivables by age.</summary>
    /// <param name="companyId">The company.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The buckets.</returns>
    [HttpGet("aging", Name = "treasury.collections.aging")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<CollectionAgingDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Aging([FromQuery(Name = "company_id")] Guid? companyId, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetCollectionAgingQuery(companyId), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("treasury.messages.collections_aging", "Receivables aging", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Raises the dunning level of the overdue collections and returns those that rose.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The collections.</returns>
    [HttpGet("dunning-readiness", Name = "treasury.collections.dunning-readiness")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<DunningReadinessDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> DunningReadiness(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new EvaluateDunningReadinessCommand(), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("treasury.messages.collections_dunning", "Dunning readiness", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Records an amount received. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="id">The collection.</param>
    /// <param name="body">The amount and the day.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The collection with the receipt.</returns>
    [HttpPost("{id:guid}/record", Name = "treasury.collections.record")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ReceivableCollectionDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Record(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<RecordCollectionCommand> validator, CancellationToken cancellationToken)
    {
        var command = await TreasurySmartPayload.RecordAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("treasury.messages.collection_recorded", "Collection recorded", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }
}
