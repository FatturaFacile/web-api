// <copyright file="ConsolidationEliminationDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.CorporateGroup;

/// <summary>An eliminated intragroup balance.</summary>
public sealed record ConsolidationEliminationDto
{
    /// <summary>Gets the type.</summary>
    public string Type { get; init; } = string.Empty;

    /// <summary>Gets the intercompany operation.</summary>
    public Guid TransactionId { get; init; }

    /// <summary>Gets the account debited.</summary>
    public string DebitAccountCode { get; init; } = string.Empty;

    /// <summary>Gets the account credited.</summary>
    public string CreditAccountCode { get; init; } = string.Empty;

    /// <summary>Gets the amount.</summary>
    public decimal Amount { get; init; }

    /// <summary>Gets the description.</summary>
    public string Description { get; init; } = string.Empty;
}
