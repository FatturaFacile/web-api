// <copyright file="GroupStoredLine.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.GroupConsolidation;

/// <summary>A translated row as a run stores it: the row the translation route shows, with the group account and the tag the worksheet needs.</summary>
public sealed record GroupStoredLine
{
    /// <summary>Gets the source account.</summary>
    public string AccountCode { get; init; } = string.Empty;

    /// <summary>Gets the group account; runs stored before it was kept have none.</summary>
    public string? GroupAccountCode { get; init; }

    /// <summary>Gets the intercompany tag.</summary>
    public string? IcTag { get; init; }

    /// <summary>Gets the nature.</summary>
    public string Nature { get; init; } = string.Empty;

    /// <summary>Gets the local balance.</summary>
    public string LocalBalance { get; init; } = string.Empty;

    /// <summary>Gets the rate type.</summary>
    public string RateTypeApplied { get; init; } = string.Empty;

    /// <summary>Gets the rate.</summary>
    public string Rate { get; init; } = string.Empty;

    /// <summary>Gets the translated balance.</summary>
    public string TranslatedBalance { get; init; } = string.Empty;
}
