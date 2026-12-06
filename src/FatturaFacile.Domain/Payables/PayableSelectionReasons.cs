// <copyright file="PayableSelectionReasons.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Payables;

/// <summary>
/// Why a row is in a payment run.
/// </summary>
public static class PayableSelectionReasons
{
    /// <summary>The invoice falls due by the cutoff date.</summary>
    public const string Due = "due";

    /// <summary>The invoice is paid early to earn the cash discount.</summary>
    public const string Skonto = "skonto";

    /// <summary>The row is a credit note offset against the invoices.</summary>
    public const string CreditNote = "credit_note";
}
