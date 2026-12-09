// <copyright file="AdventureParksTicketsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.AdventureParks;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.AdventureParks.Common;
using FatturaFacile.Application.AdventureParks.Tickets;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The timed-slot tickets and the dressing desk: booking, scanner lookup, hand-out and return of the equipment, briefing,
/// start of the course and no-show.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/adventure-parks/tickets")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class AdventureParksTicketsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>Lists the tickets of a day or a state.</summary>
    /// <param name="date">Only this day, as "yyyy-MM-dd".</param>
    /// <param name="status">Only this state.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The tickets by day, slot time and booking code.</returns>
    [HttpGet("", Name = "adventure-parks.tickets.index")]
    [ModuleAccess(AdventureParksModule.Name)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<TicketDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Index([FromQuery] string? date, [FromQuery] string? status, CancellationToken cancellationToken) =>
        await MessageAsync(await mediator.Send(new ListTicketsQuery(date, status), cancellationToken).ConfigureAwait(false), "adventure_parks.messages.loaded", "Park data loaded.", StatusCodes.Status200OK, cancellationToken).ConfigureAwait(false);

    /// <summary>Books a timed slot; it fails with "slot_sold_out" when the harnesses of a size are exhausted.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The ticket.</returns>
    [HttpPost("", Name = "adventure-parks.tickets.store")]
    [ModuleAccess(AdventureParksModule.Name, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<TicketDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Store([FromBody] JsonElement body, [FromServices] IValidator<BookTicketCommand> validator, CancellationToken cancellationToken)
    {
        var command = await AdventureParksTicketPayload.BookTicketAsync(body, validator, cancellationToken).ConfigureAwait(false);
        return await MessageAsync(await mediator.Send(command, cancellationToken).ConfigureAwait(false), "adventure_parks.messages.ticket_booked", "Slot booked.", StatusCodes.Status201Created, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Scanner lookup by booking code or public token.</summary>
    /// <param name="codeOrToken">The booking code or the token.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The ticket.</returns>
    [HttpGet("by-code/{codeOrToken}", Name = "adventure-parks.tickets.by-code")]
    [ModuleAccess(AdventureParksModule.Name)]
    [ProducesResponseType<ApiResponse<TicketDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ByCode(string codeOrToken, CancellationToken cancellationToken) =>
        await MessageAsync(await mediator.Send(new GetTicketByCodeQuery(codeOrToken), cancellationToken).ConfigureAwait(false), "adventure_parks.messages.loaded", "Park data loaded.", StatusCodes.Status200OK, cancellationToken).ConfigureAwait(false);

    /// <summary>Gets a ticket with its participants and equipment.</summary>
    /// <param name="id">The identifier of the ticket.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The ticket.</returns>
    [HttpGet("{id:guid}", Name = "adventure-parks.tickets.show")]
    [ModuleAccess(AdventureParksModule.Name)]
    [ProducesResponseType<ApiResponse<TicketDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken) =>
        await MessageAsync(await mediator.Send(new GetTicketQuery(id), cancellationToken).ConfigureAwait(false), "adventure_parks.messages.loaded", "Park data loaded.", StatusCodes.Status200OK, cancellationToken).ConfigureAwait(false);

    /// <summary>Hands a PPE item to a participant by barcode.</summary>
    /// <param name="id">The identifier of the ticket.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The ticket with the assignment.</returns>
    [HttpPost("{id:guid}/assign-ppe", Name = "adventure-parks.tickets.assign-ppe")]
    [ModuleAccess(AdventureParksModule.Name, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<TicketDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> AssignPpe(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<AssignPpeCommand> validator, CancellationToken cancellationToken)
    {
        var command = await AdventureParksTicketPayload.AssignPpeAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        return await MessageAsync(await mediator.Send(command, cancellationToken).ConfigureAwait(false), "adventure_parks.messages.ppe_assigned", "Equipment handed out.", StatusCodes.Status200OK, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Records the safety briefing given by an instructor.</summary>
    /// <param name="id">The identifier of the ticket.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The ticket.</returns>
    [HttpPost("{id:guid}/briefing", Name = "adventure-parks.tickets.briefing")]
    [ModuleAccess(AdventureParksModule.Name, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<TicketDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Briefing(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<RecordBriefingCommand> validator, CancellationToken cancellationToken)
    {
        var command = await AdventureParksTicketPayload.BriefingAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        return await MessageAsync(await mediator.Send(command, cancellationToken).ConfigureAwait(false), "adventure_parks.messages.briefing_done", "Safety briefing recorded.", StatusCodes.Status200OK, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Marks a ticket as no-show and frees its harnesses in the stock.</summary>
    /// <param name="id">The identifier of the ticket.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The ticket.</returns>
    [HttpPost("{id:guid}/no-show", Name = "adventure-parks.tickets.no-show")]
    [ModuleAccess(AdventureParksModule.Name, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<TicketDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> NoShow(Guid id, CancellationToken cancellationToken) =>
        await MessageAsync(await mediator.Send(new MarkNoShowCommand(id), cancellationToken).ConfigureAwait(false), "adventure_parks.messages.ticket_no_show", "Booking marked as no-show.", StatusCodes.Status200OK, cancellationToken).ConfigureAwait(false);

    /// <summary>Takes the equipment back: rental cycle and usage hours of each item.</summary>
    /// <param name="id">The identifier of the ticket.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The ticket.</returns>
    [HttpPost("{id:guid}/return-ppe", Name = "adventure-parks.tickets.return-ppe")]
    [ModuleAccess(AdventureParksModule.Name, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<TicketDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> ReturnPpe(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<ReturnPpeCommand> validator, CancellationToken cancellationToken)
    {
        var command = await AdventureParksTicketPayload.ReturnPpeAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        return await MessageAsync(await mediator.Send(command, cancellationToken).ConfigureAwait(false), "adventure_parks.messages.ppe_returned", "Equipment returned.", StatusCodes.Status200OK, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Sends an equipped group on the course.</summary>
    /// <param name="id">The identifier of the ticket.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The ticket.</returns>
    [HttpPost("{id:guid}/start-course", Name = "adventure-parks.tickets.start-course")]
    [ModuleAccess(AdventureParksModule.Name, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<TicketDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> StartCourse(Guid id, CancellationToken cancellationToken) =>
        await MessageAsync(await mediator.Send(new StartCourseCommand(id), cancellationToken).ConfigureAwait(false), "adventure_parks.messages.course_started", "The group is on the course.", StatusCodes.Status200OK, cancellationToken).ConfigureAwait(false);

    private async Task<IActionResult> MessageAsync<T>(T data, string key, string fallback, int status, CancellationToken cancellationToken)
    {
        var message = await messages.TranslateAsync(key, fallback, cancellationToken).ConfigureAwait(false);
        return StatusCode(status, ApiResponse.Success(data, message));
    }
}
