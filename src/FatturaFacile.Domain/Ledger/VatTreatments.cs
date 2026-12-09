// <copyright file="VatTreatments.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Ledger;

/// <summary>
/// How the VAT of a journal line differs from the ordinary one (Laravel "VatLedgerReader::TREATMENT_*").
/// </summary>
public static class VatTreatments
{
    /// <summary>
    /// The customer, a public administration, pays the VAT to the revenue office.
    /// </summary>
    public const string SplitPayment = "split_payment";

    /// <summary>
    /// The VAT is due by the customer under the reverse charge.
    /// </summary>
    public const string ReverseCharge = "reverse_charge";
}
