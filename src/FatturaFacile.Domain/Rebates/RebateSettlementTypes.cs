// <copyright file="RebateSettlementTypes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Rebates;

/// <summary>
/// How a rebate is settled.
/// </summary>
public static class RebateSettlementTypes
{
    /// <summary>A customer rebate: a credit note to the customer.</summary>
    public const string CreditNoteDraft = "credit_note_draft";

    /// <summary>A supplier rebate: a claim on the supplier.</summary>
    public const string SupplierClaim = "supplier_claim";

    /// <summary>Gets every accepted value.</summary>
    public static IReadOnlyList<string> All { get; } = [CreditNoteDraft, SupplierClaim];
}
