// <copyright file="RmaEngineReasons.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.RmaEngine;

/// <summary>
/// Why a line comes back (Laravel enum "ReturnReasonCode"). Defects, wrong items, transit damage and warranty claims are the seller's
/// responsibility; customer remorse is a commercial return.
/// </summary>
public static class RmaEngineReasons
{
    /// <summary>The goods are defective.</summary>
    public const string Defective = "defective";

    /// <summary>The seller sent the wrong item.</summary>
    public const string WrongItemSent = "wrong_item_sent";

    /// <summary>The goods were damaged in transit.</summary>
    public const string DamagedInTransit = "damaged_in_transit";

    /// <summary>The customer changed their mind.</summary>
    public const string CustomerRemorse = "customer_remorse";

    /// <summary>A warranty claim.</summary>
    public const string WarrantyClaim = "warranty_claim";

    /// <summary>Gets every reason.</summary>
    public static IReadOnlyList<string> All { get; } = [Defective, WrongItemSent, DamagedInTransit, CustomerRemorse, WarrantyClaim];

    /// <summary>
    /// Tells whether a return is commercial (no fault of the seller): a restocking fee may apply.
    /// </summary>
    /// <param name="reason">The reason.</param>
    /// <returns><see langword="true"/> for customer remorse.</returns>
    public static bool IsCommercial(string reason) => string.Equals(reason, CustomerRemorse, StringComparison.Ordinal);

    /// <summary>
    /// Tells whether a reason is judged against the warranty period instead of the return window.
    /// </summary>
    /// <param name="reason">The reason.</param>
    /// <returns><see langword="true"/> for defective goods and warranty claims.</returns>
    public static bool IsWarrantyBound(string reason) =>
        string.Equals(reason, Defective, StringComparison.Ordinal) || string.Equals(reason, WarrantyClaim, StringComparison.Ordinal);
}
