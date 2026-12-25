// <copyright file="UnmappedAccountDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.StatutoryFinancials;

/// <summary>An account placed by its type or class only.</summary>
public sealed record UnmappedAccountDto
{
    /// <summary>Gets the account code.</summary>
    public string AccountCode { get; init; } = string.Empty;

    /// <summary>Gets the account name.</summary>
    public string AccountName { get; init; } = string.Empty;

    /// <summary>Gets the line used.</summary>
    public string? Line { get; init; }

    /// <summary>Gets the line label.</summary>
    public string? LineLabel { get; init; }
}
