// <copyright file="SupplierAsnStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.SupplierPortals;

/// <summary>
/// The statuses of a shipping notice: draft, submitted, receiving, received; cancelled until receiving starts.
/// </summary>
public static class SupplierAsnStatuses
{
    /// <summary>Being prepared by the supplier.</summary>
    public const string Draft = "DRAFT";

    /// <summary>Announced to the buyer.</summary>
    public const string Submitted = "SUBMITTED";

    /// <summary>The warehouse is receiving it.</summary>
    public const string Receiving = "RECEIVING";

    /// <summary>Everything announced arrived.</summary>
    public const string Received = "RECEIVED";

    /// <summary>Withdrawn by the supplier.</summary>
    public const string Cancelled = "CANCELLED";

    /// <summary>Gets every status.</summary>
    public static IReadOnlyList<string> All { get; } = [Draft, Submitted, Receiving, Received, Cancelled];

    /// <summary>Gets the statuses in which the goods are on their way.</summary>
    public static IReadOnlyList<string> InTransit { get; } = [Submitted, Receiving];
}
