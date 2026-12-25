// <copyright file="GroupTranslatedLine.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.GroupConsolidation;

/// <summary>A translated row.</summary>
public sealed record GroupTranslatedLine
{
    /// <summary>Gets the source account.</summary>
    public required string AccountCode { get; init; }

    /// <summary>Gets the group account.</summary>
    public required string GroupCode { get; init; }

    /// <summary>Gets the nature.</summary>
    public required string Nature { get; init; }

    /// <summary>Gets the local balance.</summary>
    public required decimal Local { get; init; }

    /// <summary>Gets the rate type applied.</summary>
    public required string RateType { get; init; }

    /// <summary>Gets the rate.</summary>
    public required decimal Rate { get; init; }

    /// <summary>Gets the translated balance.</summary>
    public required decimal Translated { get; init; }

    /// <summary>Gets the counterparty.</summary>
    public Guid? CounterpartyNodeId { get; init; }

    /// <summary>Gets the intercompany tag.</summary>
    public string? IcTag { get; init; }

    /// <summary>Gets a value indicating whether the row is a memo that stays out of the totals.</summary>
    public bool IsMemo => string.Equals(IcTag, GroupAccounts.InTransitTag, StringComparison.Ordinal);
}
