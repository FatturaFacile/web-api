// <copyright file="IntercompanyDocumentDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.CorporateGroup;

/// <summary>A document of an intercompany operation.</summary>
public sealed record IntercompanyDocumentDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the operation.</summary>
    public Guid TransactionId { get; init; }

    /// <summary>Gets the company that owns the document.</summary>
    public Guid CompanyId { get; init; }

    /// <summary>Gets the other company.</summary>
    public Guid CounterpartyCompanyId { get; init; }

    /// <summary>Gets the side.</summary>
    public string Side { get; init; } = string.Empty;

    /// <summary>Gets the document type.</summary>
    public string DocumentType { get; init; } = string.Empty;

    /// <summary>Gets the series.</summary>
    public string SeriesCode { get; init; } = string.Empty;

    /// <summary>Gets the number.</summary>
    public string DocumentNumber { get; init; } = string.Empty;

    /// <summary>Gets the date.</summary>
    public DateOnly DocumentDate { get; init; }

    /// <summary>Gets the currency.</summary>
    public string Currency { get; init; } = string.Empty;

    /// <summary>Gets the net amount.</summary>
    public decimal NetAmount { get; init; }

    /// <summary>Gets the tax amount.</summary>
    public decimal TaxAmount { get; init; }

    /// <summary>Gets the gross amount.</summary>
    public decimal GrossAmount { get; init; }

    /// <summary>Gets the lines.</summary>
    public IReadOnlyList<IntercompanyDocumentLineDto> Lines { get; init; } = [];

    /// <summary>Gets the status.</summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>Gets the journal entry of an invoice.</summary>
    public Guid? JournalEntryId { get; init; }
}
