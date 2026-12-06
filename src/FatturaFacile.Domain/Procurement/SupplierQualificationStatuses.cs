// <copyright file="SupplierQualificationStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Procurement;

/// <summary>
/// The qualification statuses of a supplier (Laravel "SupplierQualificationStatus").
/// </summary>
public static class SupplierQualificationStatuses
{
    /// <summary>
    /// A supplier that was only registered.
    /// </summary>
    public const string Prospect = "prospect";

    /// <summary>
    /// A supplier under qualification.
    /// </summary>
    public const string InQualification = "in_qualification";

    /// <summary>
    /// A qualified supplier (the default of a new supplier).
    /// </summary>
    public const string Qualified = "qualified";

    /// <summary>
    /// A supplier qualified under conditions.
    /// </summary>
    public const string Conditional = "conditional";

    /// <summary>
    /// A preferred supplier.
    /// </summary>
    public const string Preferred = "preferred";

    /// <summary>
    /// A supplier whose qualification expired.
    /// </summary>
    public const string Expired = "expired";

    /// <summary>
    /// A suspended supplier.
    /// </summary>
    public const string Suspended = "suspended";

    /// <summary>
    /// A disqualified supplier.
    /// </summary>
    public const string Disqualified = "disqualified";

    /// <summary>
    /// A blacklisted supplier.
    /// </summary>
    public const string Blacklisted = "blacklisted";

    private static readonly string[] AllStatuses =
    [
        Prospect,
        InQualification,
        Qualified,
        Conditional,
        Preferred,
        Expired,
        Suspended,
        Disqualified,
        Blacklisted,
    ];

    private static readonly string[] OrderableStatuses = [Qualified, Conditional, Preferred];

    /// <summary>
    /// Gets every status.
    /// </summary>
    public static IReadOnlyList<string> All => AllStatuses;

    /// <summary>
    /// Determines whether a value is a status.
    /// </summary>
    /// <param name="status">The value.</param>
    /// <returns><see langword="true"/> when the value is a known status.</returns>
    public static bool IsValid(string? status) => status is not null && AllStatuses.Contains(status, StringComparer.Ordinal);

    /// <summary>
    /// Determines whether a supplier in the status may receive purchase orders.
    /// </summary>
    /// <param name="status">The status.</param>
    /// <returns><see langword="true"/> for qualified, conditional and preferred suppliers.</returns>
    public static bool CanOrder(string? status) => status is not null && OrderableStatuses.Contains(status, StringComparer.Ordinal);
}
