// <copyright file="PaymentProposalReasons.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Treasury;

/// <summary>
/// Why an invoice is on a payment proposal (Laravel "PaymentProposalLine").
/// </summary>
public static class PaymentProposalReasons
{
    /// <summary>The invoice falls due before the end of the period of the proposal.</summary>
    public const string Due = "due";

    /// <summary>The early payment discount is still open on the execution day.</summary>
    public const string Discount = "discount";
}
