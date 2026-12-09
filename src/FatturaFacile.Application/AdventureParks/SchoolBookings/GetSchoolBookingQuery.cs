// <copyright file="GetSchoolBookingQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.AdventureParks.SchoolBookings;

/// <summary>
/// Gets a school booking.
/// </summary>
/// <param name="Id">The booking.</param>
public sealed record GetSchoolBookingQuery(Guid Id) : IRequest<SchoolBookingDto>;
