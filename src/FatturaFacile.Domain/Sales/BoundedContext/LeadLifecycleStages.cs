// <copyright file="LeadLifecycleStages.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Sales.BoundedContext;

/// <summary>
/// The accepted codes of the Laravel enum behind "LeadLifecycleStages".
/// </summary>
public static class LeadLifecycleStages
{
    /// <summary>
    /// The code "captured".
    /// </summary>
    public const string Captured = "captured";

    /// <summary>
    /// The code "enriched".
    /// </summary>
    public const string Enriched = "enriched";

    /// <summary>
    /// The code "mql".
    /// </summary>
    public const string Mql = "mql";

    /// <summary>
    /// The code "sql".
    /// </summary>
    public const string Sql = "sql";

    /// <summary>
    /// The code "converted".
    /// </summary>
    public const string Converted = "converted";

    /// <summary>
    /// The code "disqualified".
    /// </summary>
    public const string Disqualified = "disqualified";

    /// <summary>
    /// Gets every accepted code.
    /// </summary>
    public static IReadOnlyList<string> Values { get; } = [Captured, Enriched, Mql, Sql, Converted, Disqualified];
}
