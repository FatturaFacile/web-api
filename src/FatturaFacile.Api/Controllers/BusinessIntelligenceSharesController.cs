// <copyright file="BusinessIntelligenceSharesController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.BusinessIntelligence;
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

/// <summary>Sharing of dashboards and saved queries with members.</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route(BusinessIntelligenceRoutes.Root)]
[Produces("application/json")]
[RequireTenantContext]
public sealed class BusinessIntelligenceSharesController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>The members a record is shared with (owner or administrator).</summary>
    /// <param name="resourceType">dashboard or saved_query.</param>
    /// <param name="resourceId">The record.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("shares", Name = "business-intelligence.shares.index")]
    [ModuleAccess(BusinessIntelligenceRoutes.Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<ShareDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Index(
        [FromQuery(Name = "resource_type")] string? resourceType,
        [FromQuery(Name = "resource_id")] Guid? resourceId,
        CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListSharesQuery(resourceType, resourceId), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, await MessageAsync("sharesListed", "Shares retrieved", cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>Shares a record with a member, or changes the permission.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("shares", Name = "business-intelligence.shares.store")]
    [ModuleAccess(BusinessIntelligenceRoutes.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ShareDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> Store([FromBody] JsonElement body, [FromServices] IValidator<SaveShareCommand> validator, CancellationToken cancellationToken)
    {
        var command = await SharePayload.ReadAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await MessageAsync("shareSaved", "Share saved", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result, message));
    }

    /// <summary>Withdraws a share.</summary>
    /// <param name="id">The share.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpDelete("shares/{id:guid}", Name = "business-intelligence.shares.destroy")]
    [ModuleAccess(BusinessIntelligenceRoutes.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> Destroy(Guid id, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new DeleteShareCommand(id), cancellationToken).ConfigureAwait(false);
        return NoContent();
    }

    private Task<string> MessageAsync(string key, string fallback, CancellationToken cancellationToken) =>
        messages.TranslateAsync(BusinessIntelligenceRoutes.Messages + key, fallback, cancellationToken);
}
