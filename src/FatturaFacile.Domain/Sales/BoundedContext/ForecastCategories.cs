// <copyright file="ForecastCategories.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Sales.BoundedContext;

/// <summary>
/// The accepted codes of the Laravel enum behind "ForecastCategories".
/// </summary>
public static class ForecastCategories
{
    /// <summary>
    /// The code "pipeline".
    /// </summary>
    public const string Pipeline = "pipeline";

    /// <summary>
    /// The code "best_case".
    /// </summary>
    public const string BestCase = "best_case";

    /// <summary>
    /// The code "commit".
    /// </summary>
    public const string Commit = "commit";

    /// <summary>
    /// The code "closed_won".
    /// </summary>
    public const string ClosedWon = "closed_won";

    /// <summary>
    /// The code "omitted".
    /// </summary>
    public const string Omitted = "omitted";

    /// <summary>
    /// Gets every accepted code.
    /// </summary>
    public static IReadOnlyList<string> Values { get; } = [Pipeline, BestCase, Commit, ClosedWon, Omitted];
}
