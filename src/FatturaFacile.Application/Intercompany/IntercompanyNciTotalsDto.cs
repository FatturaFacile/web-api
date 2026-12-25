// <copyright file="IntercompanyNciTotalsDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Intercompany;

/// <summary>
/// The non-controlling interests of the whole group.
/// </summary>
public sealed record IntercompanyNciTotalsDto
{
    /// <summary>Gets the share of the net assets.</summary>
    public string NetAssets { get; init; } = string.Empty;

    /// <summary>Gets the share of the result.</summary>
    public string Profit { get; init; } = string.Empty;
}
