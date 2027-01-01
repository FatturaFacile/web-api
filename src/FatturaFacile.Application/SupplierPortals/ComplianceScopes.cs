// <copyright file="ComplianceScopes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>What an emergency override covers.</summary>
public static class ComplianceScopes
{
    /// <summary>Purchase orders.</summary>
    public const string PurchaseOrder = "PURCHASE_ORDER";

    /// <summary>Payments.</summary>
    public const string Payment = "PAYMENT";

    /// <summary>Orders and payments.</summary>
    public const string Both = "BOTH";

    /// <summary>The longest an override may last, in days.</summary>
    public const int OverrideMaxDays = 90;

    /// <summary>Gets every scope.</summary>
    public static IReadOnlyList<string> All { get; } = [PurchaseOrder, Payment, Both];
}
