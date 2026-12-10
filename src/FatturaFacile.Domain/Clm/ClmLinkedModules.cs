// <copyright file="ClmLinkedModules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Clm;

/// <summary>
/// The modules whose records can be linked to a CLM contract.
/// </summary>
public static class ClmLinkedModules
{
    /// <summary>The value "MOD_039_SUBSCRIPTION".</summary>
    public const string Subscription = "MOD_039_SUBSCRIPTION";

    /// <summary>The value "MOD_049_BLANKET_PO".</summary>
    public const string BlanketPurchaseOrder = "MOD_049_BLANKET_PO";

    /// <summary>The value "MOD_015_VENDOR_BILL".</summary>
    public const string VendorBill = "MOD_015_VENDOR_BILL";

    /// <summary>The value "MOD_022_ACCRUAL".</summary>
    public const string Accrual = "MOD_022_ACCRUAL";

    /// <summary>Gets every accepted value.</summary>
    public static IReadOnlyList<string> All { get; } = [Subscription, BlanketPurchaseOrder, VendorBill, Accrual];
}
