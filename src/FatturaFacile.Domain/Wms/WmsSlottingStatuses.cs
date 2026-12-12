// <copyright file="WmsSlottingStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Wms;

/// <summary>
/// The statuses of a slotting recommendation (Laravel "WmsSlottingRecommendation::Statuses").
/// </summary>
public static class WmsSlottingStatuses
{
    /// <summary>The recommendation waits for a decision.</summary>
    public const string Pending = "pending";

    /// <summary>The recommendation was accepted and a move task created.</summary>
    public const string Accepted = "accepted";

    /// <summary>The recommendation was rejected.</summary>
    public const string Rejected = "rejected";

    /// <summary>Gets every accepted value.</summary>
    public static IReadOnlyList<string> All { get; } = [Pending, Accepted, Rejected];
}
