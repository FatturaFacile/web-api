// <copyright file="BiMeasureRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.BusinessIntelligence;

/// <summary>The limits of calculated measures, saved queries and explorer requests.</summary>
public static class BiMeasureRules
{
    /// <summary>The pattern of a dataset or measure key.</summary>
    public const string KeyPattern = @"\A[a-z][a-z0-9_]{0,39}\z";

    /// <summary>The unit used when none is given.</summary>
    public const string DefaultUnit = "number";

    /// <summary>The number of decimals used when none is given.</summary>
    public const int DefaultScale = 2;

    /// <summary>The most decimals of a calculated measure.</summary>
    public const int MaxScale = 6;

    /// <summary>The most calculated measures of a query.</summary>
    public const int MaxPerQuery = 8;

    /// <summary>Gets the units of a calculated measure.</summary>
    public static IReadOnlyList<string> Units { get; } = ["currency", "count", "quantity", "percent", "number"];

    /// <summary>Gets the snapshot schedules of a saved query.</summary>
    public static IReadOnlyList<string> SnapshotFrequencies { get; } = ["daily", "weekly", "monthly"];
}
