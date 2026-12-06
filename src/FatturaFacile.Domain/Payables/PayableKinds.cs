// <copyright file="PayableKinds.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Payables;

/// <summary>
/// The direction of a supplier open item: an invoice we owe, or a credit note the supplier owes us.
/// </summary>
public static class PayableKinds
{
    /// <summary>A supplier invoice.</summary>
    public const string Invoice = "invoice";

    /// <summary>A supplier credit note.</summary>
    public const string CreditNote = "credit_note";
}
