// <copyright file="TicketParticipantDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AdventureParks.Tickets;

/// <summary>
/// A visitor of a ticket with the equipment handed to them.
/// </summary>
/// <param name="Id">The participant.</param>
/// <param name="FullName">The name.</param>
/// <param name="IsMinor">Whether the visitor is a minor.</param>
/// <param name="BirthDate">The birth date.</param>
/// <param name="HeightCm">The height in centimetres.</param>
/// <param name="WeightKg">The weight in kilograms.</param>
/// <param name="Size">The harness size.</param>
/// <param name="Assignments">The equipment handed out.</param>
public sealed record TicketParticipantDto(
    Guid Id,
    string FullName,
    bool IsMinor,
    DateOnly? BirthDate,
    decimal? HeightCm,
    decimal? WeightKg,
    string? Size,
    IReadOnlyList<TicketAssignmentDto> Assignments);
