// <copyright file="StampStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.BillsPortfolio;

/// <summary>
/// Compliance of the stamp duty declared on a bill against the statutory amount.
/// </summary>
public static class StampStatuses
{
    /// <summary>The declared duty covers the statutory amount.</summary>
    public const string Regular = "REGOLARE";

    /// <summary>The declared duty is missing or too low.</summary>
    public const string Insufficient = "INSUFFICIENTE";

    /// <summary>No duty is owed.</summary>
    public const string NotDue = "NON_DOVUTO";

    /// <summary>Gets every status.</summary>
    public static IReadOnlyList<string> All { get; } = [Regular, Insufficient, NotDue];
}
