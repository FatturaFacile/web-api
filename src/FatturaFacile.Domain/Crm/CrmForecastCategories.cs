// <copyright file="CrmForecastCategories.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Crm;

/// <summary>The forecast categories of a deal or stage.</summary>
public static class CrmForecastCategories
{
    /// <summary>The "pipeline" value.</summary>
    public const string Pipeline = "pipeline";

    /// <summary>The "best_case" value.</summary>
    public const string BestCase = "best_case";

    /// <summary>The "commit" value.</summary>
    public const string Commit = "commit";

    /// <summary>The "closed" value.</summary>
    public const string Closed = "closed";

    /// <summary>The "omitted" value.</summary>
    public const string Omitted = "omitted";

    /// <summary>Gets every value.</summary>
    public static IReadOnlyList<string> All { get; } = [Pipeline, BestCase, Commit, Closed, Omitted];
}
