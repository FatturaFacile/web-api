// <copyright file="IntegrationsWebhooksController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Idempotency;
using FatturaFacile.Api.Integrations;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Api.TransferPricing;
using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Integrations.Webhooks;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace FatturaFacile.Api.Controllers;

/// <summary>The outbound webhooks of the tenant.</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route(IntegrationsRoutes.Root)]
[Produces("application/json")]
[RequireTenantContext]
public sealed class IntegrationsWebhooksController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>The events that can be subscribed to and the signature scheme.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The catalogue.</returns>
    [HttpGet("webhook-events", Name = "integrations.webhooks.events")]
    [ModuleAccess(IntegrationsRoutes.Module)]
    [ProducesResponseType<ApiResponse<WebhookEventsDto>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Events(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetWebhookEventsQuery(), cancellationToken).ConfigureAwait(false);
        return await OkAsync(result, "integrations.messages.webhook_events_loaded", "Webhook events loaded.", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>The endpoints, without their secrets.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A page of endpoints, or the values of a column.</returns>
    [HttpGet("webhook-endpoints", Name = "integrations.webhooks.endpoints.index")]
    [ModuleAccess(IntegrationsRoutes.Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<WebhookEndpointDto>>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> List(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListWebhookEndpointsQuery(GridRequestReader.Read(Request.Query)), cancellationToken).ConfigureAwait(false);
        return await PageAsync(result, "integrations.messages.webhook_endpoints_listed", "Webhook endpoints loaded.", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>One endpoint.</summary>
    /// <param name="id">The endpoint.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The stored endpoint.</returns>
    [HttpGet("webhook-endpoints/{id:guid}", Name = "integrations.webhooks.endpoints.show")]
    [ModuleAccess(IntegrationsRoutes.Module)]
    [ProducesResponseType<ApiResponse<WebhookEndpointDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetWebhookEndpointQuery(id), cancellationToken).ConfigureAwait(false);
        return await OkAsync(result, "integrations.messages.webhook_endpoint_loaded", "Webhook endpoint loaded.", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Creates an endpoint; the signing secret is returned only here.</summary>
    /// <param name="command">The endpoint.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The endpoint with its secret.</returns>
    [HttpPost("webhook-endpoints", Name = "integrations.webhooks.endpoints.store")]
    [ModuleAccess(IntegrationsRoutes.Module, ModuleAccessLevel.Write)]
    [RedactStoredResponse("secret")]
    [ProducesResponseType<ApiResponse<WebhookEndpointDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> Store([FromBody] CreateWebhookEndpointCommand command, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("integrations.messages.webhook_endpoint_created", "Webhook endpoint created.", cancellationToken).ConfigureAwait(false);
        Response.Headers.CacheControl = "no-store";
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result, message));
    }

    /// <summary>Changes an endpoint.</summary>
    /// <param name="id">The endpoint.</param>
    /// <param name="command">The changes.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The stored endpoint.</returns>
    [HttpPut("webhook-endpoints/{id:guid}", Name = "integrations.webhooks.endpoints.update")]
    [ModuleAccess(IntegrationsRoutes.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<WebhookEndpointDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public Task<IActionResult> Update(Guid id, [FromBody] UpdateWebhookEndpointCommand command, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(command);
        return UpdateCoreAsync(command with { Id = id }, cancellationToken);
    }

    /// <summary>Deletes an endpoint and its delivery log.</summary>
    /// <param name="id">The endpoint.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>An empty success.</returns>
    [HttpDelete("webhook-endpoints/{id:guid}", Name = "integrations.webhooks.endpoints.destroy")]
    [ModuleAccess(IntegrationsRoutes.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<object>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> Destroy(Guid id, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new DeleteWebhookEndpointCommand(id), cancellationToken).ConfigureAwait(false);
        return await OkAsync<object?>(result: null, "integrations.messages.webhook_endpoint_deleted", "Webhook endpoint deleted.", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Gives the endpoint a new signing secret, returned only here.</summary>
    /// <param name="id">The endpoint.</param>
    /// <param name="command">The overlap of the previous secret.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The endpoint with its secret.</returns>
    [HttpPost("webhook-endpoints/{id:guid}/rotate-secret", Name = "integrations.webhooks.endpoints.rotate-secret")]
    [ModuleAccess(IntegrationsRoutes.Module, ModuleAccessLevel.Write)]
    [RedactStoredResponse("secret")]
    [ProducesResponseType<ApiResponse<WebhookEndpointDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> RotateSecret(
        Guid id,
        [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] RotateWebhookSecretCommand? command,
        CancellationToken cancellationToken)
    {
        var result = await mediator.Send((command ?? new RotateWebhookSecretCommand(OverlapHours: null)) with { Id = id }, cancellationToken).ConfigureAwait(false);
        Response.Headers.CacheControl = "no-store";
        return await OkAsync(result, "integrations.messages.webhook_secret_rotated", "Signing secret rotated.", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Enables an endpoint.</summary>
    /// <param name="id">The endpoint.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The stored endpoint.</returns>
    [HttpPost("webhook-endpoints/{id:guid}/enable", Name = "integrations.webhooks.endpoints.enable")]
    [ModuleAccess(IntegrationsRoutes.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<WebhookEndpointDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> Enable(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new EnableWebhookEndpointCommand(id), cancellationToken).ConfigureAwait(false);
        return await OkAsync(result, "integrations.messages.webhook_endpoint_enabled", "Webhook endpoint enabled.", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Disables an endpoint; the waiting deliveries become dead letters.</summary>
    /// <param name="id">The endpoint.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The stored endpoint.</returns>
    [HttpPost("webhook-endpoints/{id:guid}/disable", Name = "integrations.webhooks.endpoints.disable")]
    [ModuleAccess(IntegrationsRoutes.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<WebhookEndpointDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> Disable(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new DisableWebhookEndpointCommand(id), cancellationToken).ConfigureAwait(false);
        return await OkAsync(result, "integrations.messages.webhook_endpoint_disabled", "Webhook endpoint disabled.", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Sends a signed test ping at once.</summary>
    /// <param name="id">The endpoint.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The delivery with its outcome.</returns>
    [HttpPost("webhook-endpoints/{id:guid}/test", Name = "integrations.webhooks.endpoints.test")]
    [ModuleAccess(IntegrationsRoutes.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<WebhookDeliveryDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> Test(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new TestWebhookEndpointCommand(id), cancellationToken).ConfigureAwait(false);
        return await OkAsync(result, "integrations.messages.webhook_ping_sent", "Test ping sent.", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>The delivery log.</summary>
    /// <param name="endpointId">The endpoint.</param>
    /// <param name="status">The status.</param>
    /// <param name="eventName">The event.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A page of deliveries, or the values of a column.</returns>
    [HttpGet("webhook-deliveries", Name = "integrations.webhooks.deliveries.index")]
    [ModuleAccess(IntegrationsRoutes.Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<WebhookDeliveryDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Deliveries(
        [FromQuery(Name = "endpoint_id")] string? endpointId,
        [FromQuery(Name = "status")] string? status,
        [FromQuery(Name = "event_name")] string? eventName,
        CancellationToken cancellationToken)
    {
        var query = new ListWebhookDeliveriesQuery(GridRequestReader.Read(Request.Query), endpointId, status, eventName);
        var result = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        return await PageAsync(result, "integrations.messages.webhook_deliveries_listed", "Webhook deliveries loaded.", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>A delivery with its payload and attempts.</summary>
    /// <param name="id">The delivery.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The stored delivery.</returns>
    [HttpGet("webhook-deliveries/{id:guid}", Name = "integrations.webhooks.deliveries.show")]
    [ModuleAccess(IntegrationsRoutes.Module)]
    [ProducesResponseType<ApiResponse<WebhookDeliveryDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delivery(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetWebhookDeliveryQuery(id), cancellationToken).ConfigureAwait(false);
        return await OkAsync(result, "integrations.messages.webhook_delivery_loaded", "Webhook delivery loaded.", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Queues a finished delivery again, with the same idempotency key.</summary>
    /// <param name="id">The delivery.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The queued delivery.</returns>
    [HttpPost("webhook-deliveries/{id:guid}/redeliver", Name = "integrations.webhooks.deliveries.redeliver")]
    [ModuleAccess(IntegrationsRoutes.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<WebhookDeliveryDto>>(StatusCodes.Status202Accepted)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> Redeliver(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new RedeliverWebhookCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("integrations.messages.webhook_delivery_queued", "Webhook delivery queued.", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status202Accepted, ApiResponse.Success(result, message));
    }

    private async Task<IActionResult> UpdateCoreAsync(UpdateWebhookEndpointCommand command, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return await OkAsync(result, "integrations.messages.webhook_endpoint_updated", "Webhook endpoint updated.", cancellationToken).ConfigureAwait(false);
    }

    private async Task<IActionResult> OkAsync<T>(T result, string key, string fallback, CancellationToken cancellationToken)
    {
        var message = await messages.TranslateAsync(key, fallback, cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    private async Task<IActionResult> PageAsync<T>(GridResult<T> result, string key, string fallback, CancellationToken cancellationToken)
    {
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync(key, fallback, cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }
}
