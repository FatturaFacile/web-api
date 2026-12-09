// <copyright file="WaiverTicketDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AdventureParks.Waivers;

/// <summary>
/// The booking as the public waiver page shows it.
/// </summary>
/// <param name="BookingCode">The booking code.</param>
/// <param name="SlotDate">The day.</param>
/// <param name="StartTime">The start as "HH:mm".</param>
/// <param name="EndTime">The end as "HH:mm".</param>
/// <param name="Headcount">The number of people.</param>
public sealed record WaiverTicketDto(string BookingCode, DateOnly SlotDate, string StartTime, string EndTime, int Headcount);
