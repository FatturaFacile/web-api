// <copyright file="CollaborationCalendarsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.CollaborationWorkspace;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Api.TransferPricing;
using FatturaFacile.Application.CollaborationWorkspace;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>The Outlook 365 and Google calendars a member binds to the ERP.</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localised messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route(CollaborationWorkspaceRoutes.Root)]
[Produces("application/json")]
[RequireTenantContext]
public sealed class CollaborationCalendarsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>Lists the own bindings.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The bindings.</returns>
    [HttpGet("calendar-bindings", Name = "collaboration.workspace.calendar-bindings.index")]
    [ModuleAccess(CollaborationWorkspaceRoutes.PersonalModule)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<CalendarBindingDto>>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var bindings = await mediator.Send(new ListCalendarBindingsQuery(), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(bindings, await TextAsync("bindings_listed", "Calendar bindings loaded.", cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>Lists the calendars of the linked account.</summary>
    /// <param name="provider">The calendar provider.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The calendars.</returns>
    [HttpGet("calendar-providers/{provider}/calendars", Name = "collaboration.workspace.calendar-providers.calendars")]
    [ModuleAccess(CollaborationWorkspaceRoutes.PersonalModule)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<ExternalCalendarDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status502BadGateway)]
    public async Task<IActionResult> Calendars(string provider, CancellationToken cancellationToken)
    {
        var calendars = await mediator.Send(new ListProviderCalendarsQuery(provider), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(calendars, await TextAsync("calendars_listed", "Calendars loaded.", cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>Binds a calendar. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="input">The body.</param>
    /// <param name="idempotencyKey">The retry key.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The binding.</returns>
    [HttpPost("calendar-bindings", Name = "collaboration.workspace.calendar-bindings.store")]
    [ModuleAccess(CollaborationWorkspaceRoutes.PersonalModule, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<CalendarBindingDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> Store(
        [FromBody] CreateCalendarBindingInput input,
        [FromHeader(Name = "Idempotency-Key")] string? idempotencyKey,
        CancellationToken cancellationToken)
    {
        var binding = await mediator.Send(new CreateCalendarBindingCommand(input, idempotencyKey), cancellationToken).ConfigureAwait(false);
        var message = await TextAsync("binding_created", "Calendar bound.", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Success(binding, message));
    }

    /// <summary>Changes a binding.</summary>
    /// <param name="id">The binding.</param>
    /// <param name="input">The body.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The changed binding.</returns>
    [HttpPatch("calendar-bindings/{id:guid}", Name = "collaboration.workspace.calendar-bindings.update")]
    [ModuleAccess(CollaborationWorkspaceRoutes.PersonalModule, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<CalendarBindingDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateCalendarBindingInput input, CancellationToken cancellationToken)
    {
        var binding = await mediator.Send(new UpdateCalendarBindingCommand(id, input), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(binding, await TextAsync("binding_updated", "Calendar binding updated.", cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>Removes a binding; the events already in the calendar stay.</summary>
    /// <param name="id">The binding.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>No content.</returns>
    [HttpDelete("calendar-bindings/{id:guid}", Name = "collaboration.workspace.calendar-bindings.destroy")]
    [ModuleAccess(CollaborationWorkspaceRoutes.PersonalModule, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> Destroy(Guid id, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new DeleteCalendarBindingCommand(id), cancellationToken).ConfigureAwait(false);
        return NoContent();
    }

    /// <summary>Synchronises a binding now.</summary>
    /// <param name="id">The binding.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The binding and the report.</returns>
    [HttpPost("calendar-bindings/{id:guid}/sync-now", Name = "collaboration.workspace.calendar-bindings.sync-now")]
    [ModuleAccess(CollaborationWorkspaceRoutes.PersonalModule, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<CalendarSyncResultDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> SyncNow(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new SyncCalendarBindingCommand(id), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, await TextAsync("sync_completed", "Synchronisation completed.", cancellationToken).ConfigureAwait(false)));
    }

    private Task<string> TextAsync(string key, string fallback, CancellationToken cancellationToken) =>
        messages.TranslateAsync("collaboration_workspace.messages." + key, fallback, cancellationToken);
}
