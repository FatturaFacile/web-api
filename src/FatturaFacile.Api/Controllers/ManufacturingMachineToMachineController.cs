// <copyright file="ManufacturingMachineToMachineController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text;
using Asp.Versioning;
using FatturaFacile.Api.Hosting;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.ManufacturingEdge.Telemetry;
using FatturaFacile.Application.ManufacturingMes;
using FatturaFacile.Application.ManufacturingMes.Feedback;
using FatturaFacile.Application.ManufacturingMes.Sync;
using FatturaFacile.Application.Responses;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The signed service calls of edge gateways and of the MES Core. The HMAC signature of the raw body is the credential and
/// selects the company: no session, cookie or CSRF token is involved. MES answers keep the wire format of the MES Core.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/manufacturing")]
[Produces("application/json")]
[AllowAnonymous]
[EnableRateLimiting(RateLimitingSettings.ManufacturingMachinePolicy)]
public sealed class ManufacturingMachineToMachineController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const int MaximumBodyBytes = 2 * 1024 * 1024;
    private const string GatewayHeader = "X-Gateway-Id";
    private const string GatewaySignatureHeader = "X-Signature";
    private const string MesSignatureHeader = "X-Mes-Signature";
    private const string Resources = "{resource:regex(^(machines|work-orders|shift-calendars|reason-codes)$)}";

    /// <summary>
    /// Ingests machine state events {events:[{event_uuid, machine_id, state, occurred_at, payload?}]}, signed with the hex
    /// HMAC-SHA256 of the raw body in "X-Signature" for the gateway in "X-Gateway-Id".
    /// </summary>
    /// <param name="gatewayId">The gateway.</param>
    /// <param name="signature">The signature.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The counts.</returns>
    [HttpPost("edge/telemetry", Name = "manufacturing.edge.telemetry")]
    [RequestSizeLimit(MaximumBodyBytes)]
    [ProducesResponseType<ApiResponse<StateIngestResultDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Telemetry([FromHeader(Name = GatewayHeader)] string? gatewayId, [FromHeader(Name = GatewaySignatureHeader)] string? signature, CancellationToken cancellationToken)
    {
        var body = await ReadBodyAsync(cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(new IngestTelemetryCommand(gatewayId, signature, body), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("manufacturingApi.message.telemetry", "Telemetry received", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Ingests raw OPC UA, MQTT or Modbus messages {protocol, messages}, signed like the telemetry.</summary>
    /// <param name="gatewayId">The gateway.</param>
    /// <param name="signature">The signature.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The counts.</returns>
    [HttpPost("edge/gateway-messages", Name = "manufacturing.edge.gateway_messages")]
    [RequestSizeLimit(MaximumBodyBytes)]
    [ProducesResponseType<ApiResponse<GatewayIngestResultDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> GatewayMessages([FromHeader(Name = GatewayHeader)] string? gatewayId, [FromHeader(Name = GatewaySignatureHeader)] string? signature, CancellationToken cancellationToken)
    {
        var body = await ReadBodyAsync(cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(new IngestGatewayMessagesCommand(gatewayId, signature, body), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("manufacturingApi.message.telemetry", "Telemetry received", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>A page of changes of a resource after the cursor, with tombstones (MES Core pull).</summary>
    /// <param name="resource">machines, work-orders, shift-calendars or reason-codes.</param>
    /// <param name="signature">The signature.</param>
    /// <param name="tenantId">The company.</param>
    /// <param name="afterSeq">The cursor.</param>
    /// <param name="updatedSince">The alternative cursor by time.</param>
    /// <param name="limit">The page size.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The page.</returns>
    [HttpGet("mes-sync/" + Resources, Name = "manufacturing.mes_sync.index")]
    [ProducesResponseType<MesSyncPageDto>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status410Gone)]
    public async Task<IActionResult> Sync(
        string resource,
        [FromHeader(Name = MesSignatureHeader)] string? signature,
        [FromHeader(Name = TenantContextHeaders.TenantId)] string? tenantId,
        [FromQuery(Name = "after_seq")] long? afterSeq,
        [FromQuery(Name = "updated_since")] DateTimeOffset? updatedSince,
        [FromQuery(Name = "limit")] int? limit,
        CancellationToken cancellationToken)
    {
        var query = new GetMesSyncPageQuery(new MesCredentials(signature, tenantId, string.Empty), resource, afterSeq, updatedSince, limit);
        return Ok(await mediator.Send(query, cancellationToken).ConfigureAwait(false));
    }

    /// <summary>A page of the revisions of a resource, to detect the drift of a replica.</summary>
    /// <param name="resource">The resource.</param>
    /// <param name="signature">The signature.</param>
    /// <param name="tenantId">The company.</param>
    /// <param name="cursor">The cursor.</param>
    /// <param name="limit">The page size.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The page.</returns>
    [HttpGet("mes-sync/" + Resources + "/manifest", Name = "manufacturing.mes_sync.manifest")]
    [ProducesResponseType<MesSyncManifestDto>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Manifest(
        string resource,
        [FromHeader(Name = MesSignatureHeader)] string? signature,
        [FromHeader(Name = TenantContextHeaders.TenantId)] string? tenantId,
        [FromQuery(Name = "cursor")] string? cursor,
        [FromQuery(Name = "limit")] int? limit,
        CancellationToken cancellationToken)
    {
        var query = new GetMesSyncManifestQuery(new MesCredentials(signature, tenantId, string.Empty), resource, cursor, limit);
        return Ok(await mediator.Send(query, cancellationToken).ConfigureAwait(false));
    }

    /// <summary>Receives OEE, alarm and count events of the MES Core; each gets its own status.</summary>
    /// <param name="signature">The signature.</param>
    /// <param name="tenantId">The company.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>207 with the results.</returns>
    [HttpPost("mes-feedback/events", Name = "manufacturing.mes_feedback.events")]
    [RequestSizeLimit(MaximumBodyBytes)]
    [ProducesResponseType<MesFeedbackResultDto>(StatusCodes.Status207MultiStatus)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Feedback([FromHeader(Name = MesSignatureHeader)] string? signature, [FromHeader(Name = TenantContextHeaders.TenantId)] string? tenantId, CancellationToken cancellationToken)
    {
        var body = await ReadBodyAsync(cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(new ReceiveMesFeedbackCommand(new MesCredentials(signature, tenantId, body)), cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status207MultiStatus, result);
    }

    /// <summary>Receives the outbox messages the MES Core relay delivers; each gets its own status.</summary>
    /// <param name="signature">The signature.</param>
    /// <param name="tenantId">The company.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>207 with the results.</returns>
    [HttpPost("mes-events", Name = "manufacturing.mes_events.store")]
    [RequestSizeLimit(MaximumBodyBytes)]
    [ProducesResponseType<MesWireResultsDto>(StatusCodes.Status207MultiStatus)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Events([FromHeader(Name = MesSignatureHeader)] string? signature, [FromHeader(Name = TenantContextHeaders.TenantId)] string? tenantId, CancellationToken cancellationToken)
    {
        var body = await ReadBodyAsync(cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(new ReceiveMesEventsCommand(new MesCredentials(signature, tenantId, body)), cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status207MultiStatus, result);
    }

    private async Task<string> ReadBodyAsync(CancellationToken cancellationToken)
    {
        using var reader = new StreamReader(Request.Body, Encoding.UTF8, detectEncodingFromByteOrderMarks: false, leaveOpen: true);
        return await reader.ReadToEndAsync(cancellationToken).ConfigureAwait(false);
    }
}
