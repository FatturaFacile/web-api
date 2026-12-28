// <copyright file="IntercompanyPaymentRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Intercompany;

namespace FatturaFacile.Application.Intercompany;

/// <summary>
/// The pure rules of the payment sync.
/// </summary>
public static class IntercompanyPaymentRules
{
    /// <summary>
    /// Settles a document: a payment that covers the amount within the tolerance closes it and keeps the rest as a variance.
    /// </summary>
    /// <param name="gross">The gross amount of the document.</param>
    /// <param name="paid">The amount paid on the source.</param>
    /// <param name="tolerance">The amount tolerance of the group.</param>
    /// <returns>The settlement.</returns>
    public static IntercompanySettlement Settle(decimal gross, decimal paid, decimal tolerance)
    {
        var remaining = gross - paid;
        var closes = paid > 0m && Math.Abs(remaining) <= tolerance;
        var applied = closes ? gross : Math.Min(paid, gross);
        return new IntercompanySettlement(applied, StateOf(applied, gross), closes ? remaining : 0m);
    }

    /// <summary>Names the state of a paid amount.</summary>
    /// <param name="paid">The paid amount.</param>
    /// <param name="gross">The gross amount.</param>
    /// <returns>Unpaid, partial or paid.</returns>
    public static string StateOf(decimal paid, decimal gross)
    {
        var settled = paid >= gross ? IntercompanyVocabulary.Paid : IntercompanyVocabulary.Partial;
        return paid <= 0m ? IntercompanyVocabulary.Unpaid : settled;
    }
}
