// <copyright file="AdventureParksSchoolBookingsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.AdventureParks;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.AdventureParks.Common;
using FatturaFacile.Application.AdventureParks.SchoolBookings;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The school trips of the educational farm: quote, booking, life cycle and the electronic invoice to the public administration.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/adventure-parks/school-bookings")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class AdventureParksSchoolBookingsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>Lists the school bookings, the latest visit first.</summary>
    /// <param name="status">Only this state.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The bookings.</returns>
    [HttpGet("", Name = "adventure-parks.school-bookings.index")]
    [ModuleAccess(AdventureParksModule.Name)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<SchoolBookingDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Index([FromQuery] string? status, CancellationToken cancellationToken) =>
        await MessageAsync(await mediator.Send(new ListSchoolBookingsQuery(status), cancellationToken).ConfigureAwait(false), "adventure_parks.messages.loaded", "Park data loaded.", StatusCodes.Status200OK, cancellationToken).ConfigureAwait(false);

    /// <summary>Books a school trip as a draft.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The booking.</returns>
    [HttpPost("", Name = "adventure-parks.school-bookings.store")]
    [ModuleAccess(AdventureParksModule.Name, ModuleAccessLevel.Write)]
    [ModuleAccess(AdventureParksModule.Manage, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<SchoolBookingDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Store([FromBody] JsonElement body, [FromServices] IValidator<CreateSchoolBookingCommand> validator, CancellationToken cancellationToken)
    {
        var command = await SchoolBookingPayload.CreateAsync(body, validator, cancellationToken).ConfigureAwait(false);
        return await MessageAsync(await mediator.Send(command, cancellationToken).ConfigureAwait(false), "adventure_parks.messages.saved", "Data saved.", StatusCodes.Status201Created, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Prices a trip without booking it: free and charged teachers, picnic seats and total.</summary>
    /// <param name="payingStudents">The paying students.</param>
    /// <param name="disabledStudents">The students with a disability.</param>
    /// <param name="accompanyingTeachers">The accompanying teachers.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The quote.</returns>
    [HttpGet("quote", Name = "adventure-parks.school-bookings.quote")]
    [ModuleAccess(AdventureParksModule.Name)]
    [ProducesResponseType<ApiResponse<SchoolQuoteDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Quote(
        [FromQuery(Name = "paying_students")] string? payingStudents,
        [FromQuery(Name = "disabled_students")] string? disabledStudents,
        [FromQuery(Name = "accompanying_teachers")] string? accompanyingTeachers,
        CancellationToken cancellationToken)
    {
        var query = new QuoteSchoolBookingQuery(payingStudents, disabledStudents, accompanyingTeachers, SchoolBookingPayload.WorkshopIds(Request.Query));
        return await MessageAsync(await mediator.Send(query, cancellationToken).ConfigureAwait(false), "adventure_parks.messages.loaded", "Park data loaded.", StatusCodes.Status200OK, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Gets a school booking.</summary>
    /// <param name="id">The identifier of the booking.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The booking.</returns>
    [HttpGet("{id:guid}", Name = "adventure-parks.school-bookings.show")]
    [ModuleAccess(AdventureParksModule.Name)]
    [ProducesResponseType<ApiResponse<SchoolBookingDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken) =>
        await MessageAsync(await mediator.Send(new GetSchoolBookingQuery(id), cancellationToken).ConfigureAwait(false), "adventure_parks.messages.loaded", "Park data loaded.", StatusCodes.Status200OK, cancellationToken).ConfigureAwait(false);

    /// <summary>Changes a booking that is not invoiced yet.</summary>
    /// <param name="id">The identifier of the booking.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The booking.</returns>
    [HttpPut("{id:guid}", Name = "adventure-parks.school-bookings.update")]
    [ModuleAccess(AdventureParksModule.Name, ModuleAccessLevel.Write)]
    [ModuleAccess(AdventureParksModule.Manage, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<SchoolBookingDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Update(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<UpdateSchoolBookingCommand> validator, CancellationToken cancellationToken)
    {
        var command = await SchoolBookingPayload.UpdateAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        return await MessageAsync(await mediator.Send(command, cancellationToken).ConfigureAwait(false), "adventure_parks.messages.saved", "Data saved.", StatusCodes.Status200OK, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Deletes a draft booking.</summary>
    /// <param name="id">The identifier of the booking.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>An empty answer.</returns>
    [HttpDelete("{id:guid}", Name = "adventure-parks.school-bookings.destroy")]
    [ModuleAccess(AdventureParksModule.Name, ModuleAccessLevel.Write)]
    [ModuleAccess(AdventureParksModule.Manage, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<object>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Destroy(Guid id, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new DeleteSchoolBookingCommand(id), cancellationToken).ConfigureAwait(false);
        return await MessageAsync<object?>(data: null, "adventure_parks.messages.deleted", "Item deleted.", StatusCodes.Status200OK, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Completes a confirmed booking after the visit.</summary>
    /// <param name="id">The identifier of the booking.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The booking.</returns>
    [HttpPost("{id:guid}/complete", Name = "adventure-parks.school-bookings.complete")]
    [ModuleAccess(AdventureParksModule.Name, ModuleAccessLevel.Write)]
    [ModuleAccess(AdventureParksModule.Manage, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<SchoolBookingDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Complete(Guid id, CancellationToken cancellationToken) =>
        await MessageAsync(await mediator.Send(new CompleteSchoolBookingCommand(id), cancellationToken).ConfigureAwait(false), "adventure_parks.messages.school_completed", "School booking completed.", StatusCodes.Status200OK, cancellationToken).ConfigureAwait(false);

    /// <summary>Confirms a draft booking.</summary>
    /// <param name="id">The identifier of the booking.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The booking.</returns>
    [HttpPost("{id:guid}/confirm", Name = "adventure-parks.school-bookings.confirm")]
    [ModuleAccess(AdventureParksModule.Name, ModuleAccessLevel.Write)]
    [ModuleAccess(AdventureParksModule.Manage, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<SchoolBookingDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Confirm(Guid id, CancellationToken cancellationToken) =>
        await MessageAsync(await mediator.Send(new ConfirmSchoolBookingCommand(id), cancellationToken).ConfigureAwait(false), "adventure_parks.messages.school_confirmed", "School booking confirmed.", StatusCodes.Status200OK, cancellationToken).ConfigureAwait(false);

    /// <summary>Generates the electronic invoice of a confirmed or completed trip, with split payment, CIG and CUP.</summary>
    /// <param name="id">The identifier of the booking.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The booking.</returns>
    [HttpPost("{id:guid}/generate-fattura-pa", Name = "adventure-parks.school-bookings.generate-fattura-pa")]
    [ModuleAccess(AdventureParksModule.Name, ModuleAccessLevel.Write)]
    [ModuleAccess(AdventureParksModule.Invoice, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<SchoolBookingDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> GenerateFatturaPa(Guid id, CancellationToken cancellationToken) =>
        await MessageAsync(await mediator.Send(new GenerateSchoolInvoiceCommand(id), cancellationToken).ConfigureAwait(false), "adventure_parks.messages.school_invoiced", "Electronic invoice generated.", StatusCodes.Status200OK, cancellationToken).ConfigureAwait(false);

    private async Task<IActionResult> MessageAsync<T>(T data, string key, string fallback, int status, CancellationToken cancellationToken)
    {
        var message = await messages.TranslateAsync(key, fallback, cancellationToken).ConfigureAwait(false);
        return StatusCode(status, ApiResponse.Success(data, message));
    }
}
