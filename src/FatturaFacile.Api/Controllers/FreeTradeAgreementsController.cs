// <copyright file="FreeTradeAgreementsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Catalog;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Catalog.Common;
using FatturaFacile.Application.Catalog.TradeAgreements;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Catalog;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// Free trade agreements, reference data shared by every tenant (Laravel "FreeTradeAgreementController": any
/// authenticated user, no module guard).
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/catalog/free-trade-agreements")]
[Produces("application/json")]
[Authorize]
[RequireTenantContext]
public sealed class FreeTradeAgreementsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const int DefaultPerPage = 15;
    private const string Resource = "free_trade_agreement";

    /// <summary>
    /// Lists the agreements by code ("is_active", grid protocol, "per_page" default 15).
    /// </summary>
    /// <param name="isActive">The active flag filter ("1", "true", "on" or "yes" mean true).</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The page or the column values.</returns>
    [HttpGet(Name = "catalog.free-trade-agreements.index")]
    [ProducesResponseType<ApiResponse<IReadOnlyList<FreeTradeAgreementDto>>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Index([FromQuery(Name = "is_active")] string? isActive, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListFreeTradeAgreementsQuery(GridRequestReader.Read(Request.Query, DefaultPerPage), QueryFlags.Parse(isActive)), cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.ForResourceAsync("list_retrieved", Resource, cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    /// <summary>
    /// Gets an agreement.
    /// </summary>
    /// <param name="id">The agreement identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The agreement.</returns>
    [HttpGet("{id:guid}", Name = "catalog.free-trade-agreements.show")]
    [ProducesResponseType<ApiResponse<FreeTradeAgreementDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken)
    {
        var agreement = await mediator.Send(new GetCatalogItemQuery<FreeTradeAgreement, FreeTradeAgreementDto>(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.ForResourceAsync("retrieved", Resource, cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(agreement, message));
    }

    /// <summary>
    /// Creates an agreement. Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="body">The agreement fields.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The created agreement.</returns>
    [HttpPost(Name = "catalog.free-trade-agreements.store")]
    [ProducesResponseType<ApiResponse<FreeTradeAgreementDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Store([FromBody] JsonElement body, [FromServices] IValidator<SaveFreeTradeAgreementCommand> validator, CancellationToken cancellationToken)
    {
        var payload = FreeTradeAgreementPayload.Parse(body);
        var agreement = await mediator.Send(await payload.EnsureTypesAsync(payload.ToCommand(id: null), validator, cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);
        var message = await messages.ForResourceAsync("created", Resource, cancellationToken).ConfigureAwait(false);
        return CreatedAtRoute("catalog.free-trade-agreements.show", new { id = agreement.Id, version = "1" }, ApiResponse.Success(agreement, message));
    }

    /// <summary>
    /// Updates the supplied fields of an agreement.
    /// </summary>
    /// <param name="id">The agreement identifier.</param>
    /// <param name="body">The fields to change.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The updated agreement.</returns>
    [HttpPut("{id:guid}", Name = "catalog.free-trade-agreements.update")]
    [HttpPatch("{id:guid}")]
    [ProducesResponseType<ApiResponse<FreeTradeAgreementDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Update(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<SaveFreeTradeAgreementCommand> validator, CancellationToken cancellationToken)
    {
        var payload = FreeTradeAgreementPayload.Parse(body);
        var agreement = await mediator.Send(await payload.EnsureTypesAsync(payload.ToCommand(id), validator, cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);
        var message = await messages.ForResourceAsync("updated", Resource, cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(agreement, message));
    }

    /// <summary>
    /// Deletes an agreement.
    /// </summary>
    /// <param name="id">The agreement identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>An envelope without data.</returns>
    [HttpDelete("{id:guid}", Name = "catalog.free-trade-agreements.destroy")]
    [ProducesResponseType<ApiResponse<object>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Destroy(Guid id, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new DeleteCatalogItemCommand<FreeTradeAgreement>(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.ForResourceAsync("deleted", Resource, cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success<object>(data: null, message));
    }
}
