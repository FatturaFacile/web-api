// <copyright file="ConsolidationTrialBalanceDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.CorporateGroup;

/// <summary>The consolidated trial balance.</summary>
public sealed record ConsolidationTrialBalanceDto
{
    /// <summary>Gets the accounts by code.</summary>
    public IReadOnlyList<ConsolidationAccountDto> Accounts { get; init; } = [];

    /// <summary>Gets the total consolidated debit.</summary>
    public decimal TotalDebit { get; init; }

    /// <summary>Gets the total consolidated credit.</summary>
    public decimal TotalCredit { get; init; }
}
