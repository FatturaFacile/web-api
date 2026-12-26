// <copyright file="DataExportFrequencies.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.DataExport;

/// <summary>How often a schedule runs.</summary>
public static class DataExportFrequencies
{
    /// <summary>Every day.</summary>
    public const string Daily = "daily";

    /// <summary>Every week.</summary>
    public const string Weekly = "weekly";

    /// <summary>Every month.</summary>
    public const string Monthly = "monthly";

    /// <summary>Gets every frequency.</summary>
    public static IReadOnlyList<string> All { get; } = [Daily, Weekly, Monthly];
}
