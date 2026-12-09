// <copyright file="TicketDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AdventureParks.Tickets;

/// <summary>
/// A ticket with its slot, harness lines, participants and the equipment handed out.
/// </summary>
/// <param name="Id">The ticket.</param>
/// <param name="BookingCode">The booking code.</param>
/// <param name="PublicToken">The public token of the waiver link.</param>
/// <param name="SlotDate">The day.</param>
/// <param name="Slot">The slot as it was booked.</param>
/// <param name="ContactName">The contact person.</param>
/// <param name="ContactEmail">The contact e-mail.</param>
/// <param name="ContactPhone">The contact phone.</param>
/// <param name="Headcount">The number of people.</param>
/// <param name="Lines">The harnesses held in the stock.</param>
/// <param name="Participants">The visitors.</param>
/// <param name="WristbandColor">The wristband colour.</param>
/// <param name="PaymentStatus">The payment state.</param>
/// <param name="Status">The state.</param>
/// <param name="WaiverSigned">Whether the waiver is signed.</param>
/// <param name="WaiverUrlPath">The path of the public waiver page.</param>
/// <param name="BriefingCompleted">Whether the safety briefing was given.</param>
/// <param name="CreatedAt">When the ticket was booked.</param>
public sealed record TicketDto(
    Guid Id,
    string BookingCode,
    string PublicToken,
    DateOnly SlotDate,
    TicketSlotDto Slot,
    string ContactName,
    string? ContactEmail,
    string? ContactPhone,
    int Headcount,
    IReadOnlyList<TicketLineDto> Lines,
    IReadOnlyList<TicketParticipantDto> Participants,
    string WristbandColor,
    string PaymentStatus,
    string Status,
    bool WaiverSigned,
    string WaiverUrlPath,
    bool BriefingCompleted,
    DateTime? CreatedAt);
