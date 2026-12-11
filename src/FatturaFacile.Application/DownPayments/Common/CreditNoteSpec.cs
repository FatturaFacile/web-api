// <copyright file="CreditNoteSpec.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.DownPayments.Common;

/// <summary>
/// A credit note against an advance invoice as the client sent it, shared by its preview and its issue.
/// </summary>
public sealed record CreditNoteSpec
{
    /// <summary>The most lines of a credit note.</summary>
    public const int MaxLines = 20;

    /// <summary>The longest reason.</summary>
    public const int ReasonMaxLength = 500;

    /// <summary>Gets the mode: total, amount or lines (required).</summary>
    public Optional<string?> Mode { get; init; }

    /// <summary>Gets the gross to credit (required for the "amount" mode).</summary>
    public Optional<decimal?> Amount { get; init; }

    /// <summary>Gets the net to credit per VAT rate (required for the "lines" mode).</summary>
    public Optional<IReadOnlyList<CreditLineSpec>?> Lines { get; init; }

    /// <summary>Gets the date of the credit note; today when omitted.</summary>
    public Optional<DateOnly?> Date { get; init; }

    /// <summary>Gets the reason.</summary>
    public Optional<string?> Reason { get; init; }

    /// <summary>Converts the form to the request the credit note engine takes.</summary>
    /// <returns>The request.</returns>
    public CreditNoteRequest ToRequest() =>
        new(
            Mode.Value ?? string.Empty,
            Amount.Value,
            Lines.Value is { } lines ? [.. lines.Select(l => new CreditLineRequest(l.VatRate.Value ?? 0m, l.Net.Value ?? 0m))] : null,
            Date.Value,
            Reason.Value);
}
