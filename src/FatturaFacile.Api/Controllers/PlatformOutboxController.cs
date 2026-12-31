// <copyright file="PlatformOutboxController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Outbox;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Api.TransferPricing;
using FatturaFacile.Application.Outbox.Catalog;
using FatturaFacile.Application.Outbox.DeadLetters;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The event platform, for owners and administrators: the dead-letter queue and the event catalog. A refused value
/// answers 422 with the localized messages in "errors" and, position by position, their translation keys in "message_keys".
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/platform")]
[Produces("application/json")]
[Authorize]
[RequireTenantContext]
[ModuleAccess("platform")]
[OutboxBindingErrors]
public sealed class PlatformOutboxController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>
    /// Lists the events of the company that could not be delivered, newest first, with a localized status label. Supports
    /// the grid query parameters.
    /// </summary>
    /// <param name="eventType">Only this event type ("event_type").</param>
    /// <param name="aggregateId">Only this aggregate ("aggregate_id").</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The dead letters with pagination meta, or the distinct values of a column.</returns>
    [HttpGet("outbox/dead-letters", Name = "api.v1.platform.outbox.dead-letters.index")]
    [ProducesResponseType<ApiResponse<IReadOnlyList<DeadLetterDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> DeadLetters(
        [FromQuery(Name = "event_type")] string? eventType,
        [FromQuery(Name = "aggregate_id")] Guid? aggregateId,
        CancellationToken cancellationToken)
    {
        var query = new ListDeadLettersQuery(GridRequestReader.Read(Request.Query), eventType, aggregateId);
        var result = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("outbox.messages.dead_letters_loaded", "Dead letters loaded", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    /// <summary>
    /// Queues dead letters of the company again: the selected "message_ids", those of an "event_type" or "aggregate_id",
    /// or all of them with "all". Consumers that already processed an event ignore it.
    /// </summary>
    /// <param name="body">The selection.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The replayed messages.</returns>
    [HttpPost("outbox/dead-letters/replay", Name = "api.v1.platform.outbox.dead-letters.replay")]
    [ModuleAccess("platform", ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ReplayResultDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public Task<IActionResult> Replay([FromBody] ReplayDeadLettersCommand body, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(body);
        return ReplayCoreAsync(body, cancellationToken);
    }

    /// <summary>Lists the published versions of the domain events.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The catalog.</returns>
    [HttpGet("events/catalog", Name = "api.v1.platform.events.catalog.index")]
    [ProducesResponseType<ApiResponse<IReadOnlyList<EventSchemaSummaryDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Catalog(CancellationToken cancellationToken)
    {
        var data = await mediator.Send(new ListEventSchemasQuery(), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("outbox.messages.schemas_loaded", "Event catalog loaded", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(data, message));
    }

    /// <summary>Gets one published version with its JSON Schema.</summary>
    /// <param name="eventType">The event type.</param>
    /// <param name="eventVersion">The version of the event contract.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The schema.</returns>
    [HttpGet("events/catalog/{eventType}/versions/{eventVersion:int}", Name = "api.v1.platform.events.catalog.show")]
    [ProducesResponseType<ApiResponse<EventSchemaDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Schema(string eventType, int eventVersion, CancellationToken cancellationToken)
    {
        var data = await mediator.Send(new GetEventSchemaQuery(eventType, eventVersion), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("outbox.messages.schema_loaded", "Event schema loaded", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(data, message));
    }

    private async Task<IActionResult> ReplayCoreAsync(ReplayDeadLettersCommand body, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(body, cancellationToken).ConfigureAwait(false);
        var template = await messages.TranslateAsync("outbox.messages.replayed", "Messages queued again: :count", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, template.Replace(":count", result.Replayed.ToString(System.Globalization.CultureInfo.InvariantCulture), StringComparison.Ordinal)));
    }
}
