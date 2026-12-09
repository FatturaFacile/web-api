// <copyright file="TicketSlotDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AdventureParks.Tickets;

/// <summary>
/// The slot of a ticket as it was booked.
/// </summary>
/// <param name="Id">The slot, empty once it is deleted.</param>
/// <param name="StartTime">The start as "HH:mm".</param>
/// <param name="EndTime">The end as "HH:mm".</param>
/// <param name="WristbandColor">The wristband colour.</param>
public sealed record TicketSlotDto(Guid? Id, string StartTime, string EndTime, string WristbandColor);
