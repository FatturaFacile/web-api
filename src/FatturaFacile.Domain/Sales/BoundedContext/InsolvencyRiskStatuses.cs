// <copyright file="InsolvencyRiskStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Sales.BoundedContext;

/// <summary>
/// The accepted codes of the Laravel enum behind "InsolvencyRiskStatuses".
/// </summary>
public static class InsolvencyRiskStatuses
{
    /// <summary>
    /// The code "performing".
    /// </summary>
    public const string Performing = "performing";

    /// <summary>
    /// The code "watchlist".
    /// </summary>
    public const string Watchlist = "watchlist";

    /// <summary>
    /// The code "credit_hold".
    /// </summary>
    public const string CreditHold = "credit_hold";

    /// <summary>
    /// The code "insolvent_legal".
    /// </summary>
    public const string InsolventLegal = "insolvent_legal";

    /// <summary>
    /// Gets every accepted code.
    /// </summary>
    public static IReadOnlyList<string> Values { get; } = [Performing, Watchlist, CreditHold, InsolventLegal];
}
