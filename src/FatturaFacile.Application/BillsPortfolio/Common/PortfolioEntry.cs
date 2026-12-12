// <copyright file="PortfolioEntry.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.BillsPortfolio;

namespace FatturaFacile.Application.BillsPortfolio.Common;

/// <summary>
/// The entry an event of an effect books.
/// </summary>
/// <param name="Effect">The effect.</param>
/// <param name="SourceType">The source document type.</param>
/// <param name="NumberPrefix">The prefix of the entry number.</param>
/// <param name="Date">The posting date.</param>
/// <param name="Description">The description.</param>
/// <param name="BankAccountId">The company bank account the "bank" lines use.</param>
/// <param name="Lines">The lines.</param>
public sealed record PortfolioEntry(
    PortfolioEffect? Effect,
    string SourceType,
    string NumberPrefix,
    DateOnly Date,
    string Description,
    Guid? BankAccountId,
    IReadOnlyList<PortfolioLine> Lines)
{
    /// <summary>Gets the source document of the entry.</summary>
    public Guid SourceId { get; init; } = Effect?.Id ?? Guid.Empty;

    /// <summary>Gets the currency.</summary>
    public string Currency { get; init; } = Effect?.Currency ?? "EUR";

    /// <summary>Gets the document number.</summary>
    public string DocumentNumber { get; init; } = Effect?.EffectNumber ?? string.Empty;
}
