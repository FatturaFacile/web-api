// <copyright file="SddReturnEventDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using FatturaFacile.Application.Currencies.Positions;
using FatturaFacile.Domain.Treasury;

namespace FatturaFacile.Application.Treasury.SddReturns;

/// <summary>A returned direct debit (Laravel "SddReturnEventResource"); the amounts are decimal strings.</summary>
/// <param name="Id">The event.</param>
/// <param name="CollectionItemId">The debit that came back.</param>
/// <param name="MandateId">The mandate.</param>
/// <param name="ReceivableItemId">The receivable.</param>
/// <param name="ReasonCode">The ISO 20022 reason code.</param>
/// <param name="ReasonDescription">The description of the reason.</param>
/// <param name="Amount">The amount of the debit.</param>
/// <param name="BankFee">The fee of the bank.</param>
/// <param name="SourceFile">The file the return was read from.</param>
/// <param name="MandateAction">What happened to the mandate.</param>
/// <param name="ReversalJournalId">The entry that reversed the collection.</param>
/// <param name="ProcessedAt">When the return was processed.</param>
[SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The fields of the resource.")]
public sealed record SddReturnEventDto(
    Guid Id,
    Guid CollectionItemId,
    Guid MandateId,
    Guid ReceivableItemId,
    string ReasonCode,
    string? ReasonDescription,
    string Amount,
    string BankFee,
    string? SourceFile,
    string? MandateAction,
    Guid? ReversalJournalId,
    DateTime ProcessedAt)
{
    /// <summary>Presents a stored event.</summary>
    /// <param name="row">The event.</param>
    /// <returns>The resource.</returns>
    public static SddReturnEventDto From(SddReturnEvent row)
    {
        ArgumentNullException.ThrowIfNull(row);
        return new SddReturnEventDto(
            row.Id,
            row.CollectionItemId,
            row.MandateId,
            row.ReceivableItemId,
            row.ReasonCode,
            row.ReasonDescription,
            CurrencyAmounts.Money(row.Amount),
            CurrencyAmounts.Money(row.BankFee),
            row.SourceFile,
            row.MandateAction,
            row.ReversalJournalId,
            row.ProcessedAt);
    }
}
