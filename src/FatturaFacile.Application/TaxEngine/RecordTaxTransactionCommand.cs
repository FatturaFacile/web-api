// <copyright file="RecordTaxTransactionCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.TaxEngine;

/// <summary>
/// Determines the treatment of a posted document line and records it in the cross-border ledger; a credit note passes the amounts of the credited
/// line and is stored with the opposite sign.
/// </summary>
public sealed record RecordTaxTransactionCommand : IRequest<TaxDeterminationDto>
{
    /// <summary>Gets the facts of the line.</summary>
    public DetermineTaxTreatmentCommand Line { get; init; } = new();

    /// <summary>Gets the document number.</summary>
    public string? DocumentNumber { get; init; }

    /// <summary>Gets the document type: "invoice" (default) or "credit_note".</summary>
    public string? DocumentType { get; init; }

    /// <summary>Gets the invoice.</summary>
    public Guid? InvoiceId { get; init; }
}
