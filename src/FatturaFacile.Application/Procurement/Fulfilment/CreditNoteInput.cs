// <copyright file="CreditNoteInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Procurement.Fulfilment;

/// <summary>
/// The body that links the credit note of the supplier to a return (Laravel "ProcurementDecisionRequest", the credit note
/// fields): a received credit note document, only its reference, or both.
/// </summary>
public sealed record CreditNoteInput
{
    /// <summary>
    /// The maximum length of the reference.
    /// </summary>
    public const int ReferenceMaxLength = 100;

    /// <summary>
    /// Gets the received credit note document (a TD04 document of the supplier of the return).
    /// </summary>
    public Guid? PassiveInvoiceId { get; init; }

    /// <summary>
    /// Gets the reference of the credit note.
    /// </summary>
    public string? CreditNoteReference { get; init; }
}
