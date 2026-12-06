// <copyright file="LandedCostStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Procurement;

/// <summary>
/// The statuses of a landed cost document.
/// </summary>
public static class LandedCostStatuses
{
    /// <summary>
    /// The status of a landed cost that is allocated but not posted yet.
    /// </summary>
    public const string Draft = "draft";

    /// <summary>
    /// The status of a landed cost whose shares were added to the receipts.
    /// </summary>
    public const string Posted = "posted";

    /// <summary>
    /// The status of a draft landed cost that was cancelled.
    /// </summary>
    public const string Cancelled = "cancelled";
}
