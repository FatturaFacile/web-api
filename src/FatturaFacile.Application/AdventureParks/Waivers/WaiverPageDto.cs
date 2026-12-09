// <copyright file="WaiverPageDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Application.AdventureParks.Waivers;

/// <summary>
/// The public waiver page of a booking: the booking, whether it is signed, the legal text and the size table.
/// </summary>
/// <param name="Ticket">The booking.</param>
/// <param name="IsSigned">Whether the waiver is signed.</param>
/// <param name="Waiver">The legal text.</param>
/// <param name="SizeTable">The measures each harness size fits.</param>
/// <param name="QrPayload">The text of the QR code of the booking.</param>
public sealed record WaiverPageDto(
    WaiverTicketDto Ticket,
    [property: JsonPropertyName("signed")] bool IsSigned,
    WaiverTextDto Waiver,
    IReadOnlyList<WaiverSizeDto> SizeTable,
    string QrPayload);
