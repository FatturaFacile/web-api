// <copyright file="SchoolBookingWorkshopDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AdventureParks.SchoolBookings;

/// <summary>
/// A workshop booked by a school trip.
/// </summary>
/// <param name="WorkshopId">The workshop.</param>
/// <param name="Code">The code of the workshop, if it still exists.</param>
/// <param name="QuantityStudents">The students who take part.</param>
public sealed record SchoolBookingWorkshopDto(Guid WorkshopId, string? Code, int QuantityStudents);
