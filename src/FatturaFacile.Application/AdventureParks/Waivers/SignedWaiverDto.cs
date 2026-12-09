// <copyright file="SignedWaiverDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;
using FatturaFacile.Application.AdventureParks.Tickets;

namespace FatturaFacile.Application.AdventureParks.Waivers;

/// <summary>
/// The answer to a signed waiver.
/// </summary>
/// <param name="IsSigned">Always <see langword="true"/>.</param>
/// <param name="QrPayload">The text of the QR code the desk scans.</param>
/// <param name="Participants">The visitors of the booking with the harness size each one got.</param>
public sealed record SignedWaiverDto([property: JsonPropertyName("signed")] bool IsSigned, string QrPayload, IReadOnlyList<TicketParticipantDto> Participants);
