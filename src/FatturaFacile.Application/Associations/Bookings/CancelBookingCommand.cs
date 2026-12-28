// <copyright file="CancelBookingCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Associations.Bookings;

/// <summary>Cancels a booking and frees the resource.</summary>
/// <param name="BookingId">The booking.</param>
public sealed record CancelBookingCommand(Guid BookingId) : IRequest<BookingDto>;
