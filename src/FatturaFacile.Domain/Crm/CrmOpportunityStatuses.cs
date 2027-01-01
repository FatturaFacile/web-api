// <copyright file="CrmOpportunityStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Crm;

/// <summary>The statuses of an opportunity.</summary>
public static class CrmOpportunityStatuses
{
    /// <summary>The "open" value.</summary>
    public const string Open = "open";

    /// <summary>The "won" value.</summary>
    public const string Won = "won";

    /// <summary>The "lost" value.</summary>
    public const string Lost = "lost";

    /// <summary>The "cancelled" value.</summary>
    public const string Cancelled = "cancelled";

    /// <summary>Gets every value.</summary>
    public static IReadOnlyList<string> All { get; } = [Open, Won, Lost, Cancelled];
}
