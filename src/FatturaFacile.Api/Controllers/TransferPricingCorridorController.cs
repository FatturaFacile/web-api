// <copyright file="TransferPricingCorridorController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Api.TransferPricing;
using FatturaFacile.Application.Responses;
using FatturaFacile.Application.TransferPricing;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>The arm's length corridor monitor and the year-end adjustments (module "transfer_pricing").</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route(TransferPricingRoutes.Root)]
[Produces("application/json")]
[RequireTenantContext]
public sealed class TransferPricingCorridorController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>The corridor monitor; "fiscal_year", "as_of" and "buffer_pct" drive it.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("corridor-monitor", Name = "transfer-pricing.corridor-monitor")]
    [ModuleAccess(TransferPricingRoutes.Module)]
    [ProducesResponseType<ApiResponse<CorridorMonitorDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Monitor(CancellationToken cancellationToken)
    {
        var query = new QueryReader(Request.Query);
        var monitor = new GetCorridorMonitorQuery(query.ReadInt("fiscal_year"), query.ReadDate("as_of"), query.ReadDecimal("buffer_pct"));
        var result = await mediator.Send(monitor, cancellationToken).ConfigureAwait(false);
        var message = await MessageAsync("loaded", "Data retrieved successfully.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Computes a year-end adjustment without storing it.</summary>
    /// <param name="id">The agreement.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("agreements/{id:guid}/year-end-adjustment/preview", Name = "transfer-pricing.year-end.preview")]
    [ModuleAccess(TransferPricingRoutes.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<CorridorIndicatorDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> Preview(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<PreviewYearEndQuery> validator, CancellationToken cancellationToken)
    {
        var query = await TransferPricingDossierPayload.PreviewAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        var message = await MessageAsync("loaded", "Data retrieved successfully.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Stores a year-end adjustment as a simulated run. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="id">The agreement.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("agreements/{id:guid}/year-end-adjustment", Name = "transfer-pricing.year-end.store")]
    [ModuleAccess(TransferPricingRoutes.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<RunDetailDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> Store(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<CreateYearEndRunCommand> validator, CancellationToken cancellationToken)
    {
        var command = await TransferPricingDossierPayload.CreateAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await MessageAsync("adjustment_created", "The year-end adjustment was generated.", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result, message));
    }

    private Task<string> MessageAsync(string key, string fallback, CancellationToken cancellationToken) =>
        messages.TranslateAsync("transferPricing.message." + key, fallback, cancellationToken);
}
