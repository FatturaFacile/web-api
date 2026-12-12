// <copyright file="ScadenzarioEntryDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Application.Treasury.Scadenzario;

/// <summary>Something that falls due.</summary>
/// <param name="Source">"receivable", "payable" or "f24_deadline".</param>
/// <param name="Id">The record, or the key of the deadline.</param>
/// <param name="Direction">"in" or "out".</param>
/// <param name="DueDate">The due date.</param>
/// <param name="Amount">The open amount, none for a deadline.</param>
/// <param name="Currency">The currency.</param>
/// <param name="Label">The document number or the deadline.</param>
/// <param name="Counterparty">The counterparty.</param>
/// <param name="Status">The status.</param>
/// <param name="Overdue">Whether the date has passed.</param>
public sealed record ScadenzarioEntryDto(
    string Source,
    string Id,
    string Direction,
    DateOnly DueDate,
    decimal? Amount,
    string Currency,
    string Label,
    string? Counterparty,
    string Status,
    bool Overdue)
{
    /// <summary>Gets the kind of a deadline, for its label.</summary>
    [JsonIgnore]
    public string? DeadlineKind { get; init; }

    /// <summary>Gets the period of a deadline.</summary>
    [JsonIgnore]
    public string? DeadlinePeriod { get; init; }
}
