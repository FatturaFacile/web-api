// <copyright file="SuggestCodingCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.AiCognitive.Suggestions;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.AiCognitive.Accounting;

/// <summary>
/// Proposes the expense account, the VAT code (Swiss MWST or Italian IVA) and the cost center of an unmapped bank transaction or an
/// expense receipt, only from the lists of the company (Laravel "AiSuggestionController@coding").
/// </summary>
public sealed record SuggestCodingCommand : ICommand<SuggestionDto>
{
    /// <summary>Gets the types of source a transaction may come from.</summary>
    public static IReadOnlyList<string> SourceTypes { get; } = ["bank_transaction", "expense_receipt", "document"];

    /// <summary>Gets the description of the transaction, from 3 to 2000 characters (required).</summary>
    public Optional<string?> Description { get; init; }

    /// <summary>Gets the amount of the transaction.</summary>
    public Optional<decimal?> Amount { get; init; }

    /// <summary>Gets the counterparty of the transaction.</summary>
    public Optional<string?> Counterparty { get; init; }

    /// <summary>Gets the type of the source, one of <see cref="SourceTypes"/> (required).</summary>
    public Optional<string?> SourceType { get; init; }

    /// <summary>Gets the reference of the source.</summary>
    public Optional<string?> SourceReference { get; init; }
}
