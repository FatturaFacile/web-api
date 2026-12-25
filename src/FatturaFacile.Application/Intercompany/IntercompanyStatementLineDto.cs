// <copyright file="IntercompanyStatementLineDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Intercompany;

/// <summary>
/// A consolidated account with its three columns.
/// </summary>
public sealed record IntercompanyStatementLineDto
{
    /// <summary>Gets the account code.</summary>
    public string AccountCode { get; init; } = string.Empty;

    /// <summary>Gets the account name.</summary>
    public string AccountName { get; init; } = string.Empty;

    /// <summary>Gets the sum of the entities.</summary>
    public string Standalone { get; init; } = string.Empty;

    /// <summary>Gets the eliminations and adjustments, manual ones included.</summary>
    public string Eliminations { get; init; } = string.Empty;

    /// <summary>Gets the consolidated amount.</summary>
    public string Consolidated { get; init; } = string.Empty;
}
