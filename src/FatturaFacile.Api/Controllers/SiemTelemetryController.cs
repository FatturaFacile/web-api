// <copyright file="SiemTelemetryController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using Asp.Versioning;
using FatturaFacile.Api.Hosting;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Siem;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Api.TransferPricing;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Responses;
using FatturaFacile.Application.Siem;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace FatturaFacile.Api.Controllers;

/// <summary>Ingestion of error reports from the clients and services.</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localised messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route(SiemRoutes.Telemetry)]
[Produces("application/json")]
public sealed class SiemTelemetryController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>Reports errors of the signed-in client or service.</summary>
    /// <param name="body">The errors.</param>
    /// <param name="tenants">The tenant provider.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The number of accepted errors.</returns>
    [HttpPost("errors", Name = "siem.telemetry.errors.store")]
    [Authorize]
    [RequireTenantContext]
    [EnableRateLimiting(RateLimitingSettings.SiemTelemetryPolicy)]
    [ProducesResponseType<ApiResponse<TelemetryAcceptedDto>>(StatusCodes.Status202Accepted)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [ProducesResponseType(StatusCodes.Status429TooManyRequests)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public Task<IActionResult> Store([FromBody] TelemetryBody body, [FromServices] ITenantProvider tenants, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(body);
        ArgumentNullException.ThrowIfNull(tenants);
        return AcceptAsync(new IngestTelemetryCommand(body.Errors, tenants.TenantId, ClientsOnly: false), cancellationToken);
    }

    /// <summary>Reports client errors before sign-in.</summary>
    /// <param name="body">The errors.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The number of accepted errors.</returns>
    [HttpPost("errors/public", Name = "siem.telemetry.errors.public")]
    [AllowAnonymous]
    [EnableRateLimiting(RateLimitingSettings.SiemPublicTelemetryPolicy)]
    [ProducesResponseType<ApiResponse<TelemetryAcceptedDto>>(StatusCodes.Status202Accepted)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [ProducesResponseType(StatusCodes.Status429TooManyRequests)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public Task<IActionResult> StorePublic([FromBody] TelemetryBody body, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(body);
        return AcceptAsync(new IngestTelemetryCommand(body.Errors, TenantId: null, ClientsOnly: true), cancellationToken);
    }

    private async Task<IActionResult> AcceptAsync(IngestTelemetryCommand command, CancellationToken cancellationToken)
    {
        var accepted = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await TextAsync("telemetry_ingested", "The errors have been received.", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status202Accepted, ApiResponse.Success(new TelemetryAcceptedDto(accepted), message));
    }

    private Task<string> TextAsync(string key, string fallback, CancellationToken cancellationToken) =>
        messages.TranslateAsync("siem_access_logs.messages." + key, fallback, cancellationToken);
}
