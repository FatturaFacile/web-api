// <copyright file="ConsolidationAccountDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.CorporateGroup;

/// <summary>An account of the consolidated trial balance.</summary>
public sealed record ConsolidationAccountDto
{
    /// <summary>Gets the code.</summary>
    public string AccountCode { get; init; } = string.Empty;

    /// <summary>Gets the name.</summary>
    public string AccountName { get; init; } = string.Empty;

    /// <summary>Gets the type.</summary>
    public string AccountType { get; init; } = string.Empty;

    /// <summary>Gets the debit of the companies.</summary>
    public decimal AggregatedDebit { get; init; }

    /// <summary>Gets the credit of the companies.</summary>
    public decimal AggregatedCredit { get; init; }

    /// <summary>Gets the debit of the eliminations.</summary>
    public decimal EliminationDebit { get; init; }

    /// <summary>Gets the credit of the eliminations.</summary>
    public decimal EliminationCredit { get; init; }

    /// <summary>Gets the consolidated debit.</summary>
    public decimal ConsolidatedDebit { get; init; }

    /// <summary>Gets the consolidated credit.</summary>
    public decimal ConsolidatedCredit { get; init; }

    /// <summary>Gets the contribution of each company, by company identifier.</summary>
    public IReadOnlyDictionary<string, ConsolidationShareDto> Companies { get; init; } = new Dictionary<string, ConsolidationShareDto>(StringComparer.Ordinal);
}
