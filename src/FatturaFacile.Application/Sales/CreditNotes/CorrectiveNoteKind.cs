// <copyright file="CorrectiveNoteKind.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Sales.CreditNotes;

/// <summary>
/// The kinds of corrective note that can be issued on a posted invoice.
/// </summary>
public enum CorrectiveNoteKind
{
    /// <summary>
    /// A credit note: it reduces what the customer owes.
    /// </summary>
    Credit = 0,

    /// <summary>
    /// A debit note: it charges the customer more than the invoice did.
    /// </summary>
    Debit = 1,
}
