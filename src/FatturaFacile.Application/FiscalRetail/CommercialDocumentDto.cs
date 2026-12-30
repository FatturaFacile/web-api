// <copyright file="CommercialDocumentDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.FiscalRetail;

/// <summary>A commercial document.</summary>
public sealed record CommercialDocumentDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the kind: sale, void or return.</summary>
    public string DocumentType { get; init; } = string.Empty;

    /// <summary>Gets the fiscal year.</summary>
    public int FiscalYear { get; init; }

    /// <summary>Gets the number in the series.</summary>
    public int SequentialNumber { get; init; }

    /// <summary>Gets the printed number.</summary>
    public string DocumentNumber { get; init; } = string.Empty;

    /// <summary>Gets the issue date.</summary>
    public DateOnly IssueDate { get; init; }

    /// <summary>Gets the payment method.</summary>
    public string? PaymentMethod { get; init; }

    /// <summary>Gets the till sale.</summary>
    public Guid? PosSaleId { get; init; }

    /// <summary>Gets the corrected document.</summary>
    public Guid? RelatedDocumentId { get; init; }

    /// <summary>Gets the net total.</summary>
    public decimal TotalNet { get; init; }

    /// <summary>Gets the VAT total.</summary>
    public decimal TotalTax { get; init; }

    /// <summary>Gets the gross total.</summary>
    public decimal TotalGross { get; init; }

    /// <summary>Gets the transmission channel.</summary>
    public string Gateway { get; init; } = string.Empty;

    /// <summary>Gets the transmission status.</summary>
    public string GatewayStatus { get; init; } = string.Empty;

    /// <summary>Gets the channel reference.</summary>
    public string? GatewayReference { get; init; }

    /// <summary>Gets the last transmission error.</summary>
    public string? GatewayError { get; init; }

    /// <summary>Gets the buyer.</summary>
    public Guid? CustomerId { get; init; }

    /// <summary>Gets the tax code of the buyer.</summary>
    public string? CustomerFiscalCode { get; init; }

    /// <summary>Gets the VAT number of the buyer.</summary>
    public string? CustomerVatNumber { get; init; }

    /// <summary>Gets the creation instant.</summary>
    public DateTime? CreatedAt { get; init; }

    /// <summary>Gets the lines; empty in lists.</summary>
    public IReadOnlyList<CommercialDocumentLineDto> Lines { get; init; } = [];
}
