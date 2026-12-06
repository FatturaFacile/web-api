// <copyright file="PurchaseOrderTypes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Purchases;

/// <summary>
/// The types of a purchase order of the procurement module (Laravel "in:standard,blanket_release,subcontract").
/// </summary>
public static class PurchaseOrderTypes
{
    /// <summary>
    /// An ordinary order (the default of the column).
    /// </summary>
    public const string Standard = "standard";

    /// <summary>
    /// A call-off released against a framework agreement.
    /// </summary>
    public const string BlanketRelease = "blanket_release";

    /// <summary>
    /// An order for work done by a subcontractor.
    /// </summary>
    public const string Subcontract = "subcontract";

    /// <summary>
    /// The supplier order of a dropship sales order: the supplier ships straight to the customer. It is created by the
    /// dropshipment endpoint only and cannot be requested through the order endpoints.
    /// </summary>
    public const string Dropship = "dropship";

    /// <summary>
    /// Gets every known order type.
    /// </summary>
    public static IReadOnlyList<string> All { get; } = [Standard, BlanketRelease, Subcontract];

    /// <summary>
    /// Determines whether a value is a known order type.
    /// </summary>
    /// <param name="value">The value.</param>
    /// <returns><see langword="true"/> when the value is a known type.</returns>
    public static bool IsValid(string? value) => value is not null && All.Contains(value, StringComparer.Ordinal);
}
