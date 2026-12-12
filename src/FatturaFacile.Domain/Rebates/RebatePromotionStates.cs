// <copyright file="RebatePromotionStates.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Rebates;

/// <summary>
/// The states of a trade promotion on a given day.
/// </summary>
public static class RebatePromotionStates
{
    /// <summary>Switched on and inside its dates.</summary>
    public const string Active = "active";

    /// <summary>Switched on and not started yet.</summary>
    public const string Scheduled = "scheduled";

    /// <summary>Switched on and already over.</summary>
    public const string Expired = "expired";

    /// <summary>Switched off.</summary>
    public const string Inactive = "inactive";

    /// <summary>Gets every accepted value.</summary>
    public static IReadOnlyList<string> All { get; } = [Active, Scheduled, Expired, Inactive];
}
