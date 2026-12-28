// <copyright file="PosZReportDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;

namespace FatturaFacile.Application.PointOfSale;

/// <summary>A Z report as returned by the API.</summary>
/// <param name="Id">The report.</param>
/// <param name="ReportNumber">The printed number.</param>
/// <param name="SequenceNumber">The progressive number of the till.</param>
/// <param name="PosSessionId">The shift.</param>
/// <param name="PosTerminalId">The till.</param>
/// <param name="GeneratedAt">When it was made.</param>
/// <param name="Payload">The stored figures.</param>
/// <param name="ContentHash">The hash of the report.</param>
/// <param name="PreviousHash">The hash of the previous report of the till.</param>
/// <param name="JournalEntryId">The general ledger entry.</param>
public sealed record PosZReportDto(
    Guid Id,
    string ReportNumber,
    int SequenceNumber,
    Guid PosSessionId,
    Guid PosTerminalId,
    DateTime GeneratedAt,
    JsonElement Payload,
    string ContentHash,
    string? PreviousHash,
    Guid? JournalEntryId);
