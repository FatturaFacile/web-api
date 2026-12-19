// <copyright file="SignaturePolicy.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ElectronicSignature;

namespace FatturaFacile.Application.ElectronicSignature;

/// <summary>
/// The statutory floor of the compliance policy: the lowest tier a document may be signed with, by kind
/// and amount (CHF and EUR are compared at par). A purchase order needs an advanced signature from 5000 and a qualified one from
/// 25000; an employment contract always needs a qualified signature (CO art. 13 ff., c.c. art. 2125 for the non-compete covenant).
/// A template of the company can tighten this floor, never relax it (see <see cref="SignaturePolicyResolver"/>).
/// </summary>
public static class SignaturePolicy
{
    private const decimal AdvancedPurchaseOrder = 5000m;
    private const decimal QualifiedPurchaseOrder = 25000m;

    /// <summary>Gets the lowest tier a document needs.</summary>
    /// <param name="signableType">The kind of document, see <see cref="SignableTypes"/>.</param>
    /// <param name="amount">The amount of the document, if it has one.</param>
    /// <returns>The tier.</returns>
    public static string MinimumLevel(string signableType, decimal? amount)
    {
        return signableType switch
        {
            SignableTypes.EmploymentContract => SignatureLevels.Feq,
            SignableTypes.PurchaseOrder => PurchaseOrderLevel(amount),
            _ => SignatureLevels.Fes,
        };
    }

    private static string PurchaseOrderLevel(decimal? amount) => amount switch
    {
        >= QualifiedPurchaseOrder => SignatureLevels.Feq,
        >= AdvancedPurchaseOrder => SignatureLevels.Fea,
        _ => SignatureLevels.Fes,
    };
}
