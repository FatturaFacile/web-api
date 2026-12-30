// <copyright file="BifrontAccountDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.StatutoryFinancials;

/// <summary>An account that changes side with its balance.</summary>
public sealed record BifrontAccountDto
{
    /// <summary>Gets the account code.</summary>
    public string AccountCode { get; init; } = string.Empty;

    /// <summary>Gets the account name.</summary>
    public string AccountName { get; init; } = string.Empty;

    /// <summary>Gets the balance, debit positive.</summary>
    public string Balance { get; init; } = string.Empty;

    /// <summary>Gets the line used.</summary>
    public string Line { get; init; } = string.Empty;

    /// <summary>Gets the line label.</summary>
    public string? LineLabel { get; init; }

    /// <summary>Gets normal or opposite.</summary>
    public string Side { get; init; } = string.Empty;
}
