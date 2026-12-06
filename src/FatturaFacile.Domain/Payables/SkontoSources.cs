// <copyright file="SkontoSources.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Payables;

/// <summary>
/// Where the cash-discount terms of a document come from.
/// </summary>
public static class SkontoSources
{
    /// <summary>The terms were set on the document itself.</summary>
    public const string Document = "document";

    /// <summary>The terms come from an agreement with the supplier.</summary>
    public const string SupplierAgreement = "supplier_agreement";

    /// <summary>The terms come from the payment term of the supplier contact.</summary>
    public const string PaymentTerm = "payment_term";
}
