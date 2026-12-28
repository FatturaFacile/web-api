// <copyright file="AssociationBookingsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Associations.Bookings;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers.Associations;

/// <summary>The bookings of courts, rooms and other resources.</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/associations")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class AssociationBookingsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = "associations";

    /// <summary>Lists the confirmed bookings (grid protocol).</summary>
    /// <param name="resourceId">Only this resource.</param>
    /// <param name="from">Ending after.</param>
    /// <param name="to">Starting before.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>Bookings retrieved.</returns>
    [HttpGet("bookings", Name = "associations.bookings.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<BookingDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Index([FromQuery(Name = "resource_id")] Guid? resourceId, [FromQuery] DateTime? from, [FromQuery] DateTime? to, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListBookingsQuery(GridRequestReader.Read(Request.Query), resourceId, from, to), cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("associations.messages.bookings_loaded", "Bookings retrieved", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    /// <summary>Books a resource.</summary>
    /// <param name="payload">The booking.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>201 with the booking.</returns>
    [HttpPost("bookings", Name = "associations.bookings.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<BookingDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> Store([FromBody] CreateBookingPayload payload, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(payload);
        return StoreCoreAsync(payload, cancellationToken);
    }

    /// <summary>Cancels a booking.</summary>
    /// <param name="id">The identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>Booking cancelled.</returns>
    [HttpPost("bookings/{id:guid}/cancel", Name = "associations.bookings.cancel")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<BookingDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Cancel(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new CancelBookingCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("associations.messages.booking_cancelled", "Booking cancelled", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    private async Task<IActionResult> StoreCoreAsync(CreateBookingPayload payload, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(
            new CreateBookingCommand(payload.ResourceId, payload.StartsAt, payload.EndsAt, payload.MemberId, payload.CourseId, payload.Title),
            cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("associations.messages.booking_created", "Booking created", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Success(result, message));
    }
}
