// <copyright file="ListSchoolBookingsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.AdventureParks.SchoolBookings;

/// <summary>
/// Lists the school bookings, the latest visit first.
/// </summary>
/// <param name="Status">Only this state.</param>
public sealed record ListSchoolBookingsQuery(string? Status) : IRequest<IReadOnlyList<SchoolBookingDto>>;
