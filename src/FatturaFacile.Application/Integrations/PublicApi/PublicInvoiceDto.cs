// <copyright file="PublicInvoiceDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.Integrations.PublicApi;

/// <summary>A sales document as the public API lists it; amounts are strings.</summary>
public record PublicInvoiceDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the number.</summary>
    public string Number { get; init; } = string.Empty;

    /// <summary>Gets the type.</summary>
    public string Type { get; init; } = string.Empty;

    /// <summary>Gets the status.</summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>Gets the payment status.</summary>
    public string PaymentStatus { get; init; } = string.Empty;

    /// <summary>Gets the customer.</summary>
    public Guid ClientId { get; init; }

    /// <summary>Gets the date.</summary>
    public DateOnly Date { get; init; }

    /// <summary>Gets the due date.</summary>
    public DateOnly? DueDate { get; init; }

    /// <summary>Gets the currency.</summary>
    public string Currency { get; init; } = string.Empty;

    /// <summary>Gets the net total.</summary>
    [FixedScaleDecimal(2)]
    public decimal TotalNet { get; init; }

    /// <summary>Gets the tax total.</summary>
    [FixedScaleDecimal(2)]
    public decimal TotalTax { get; init; }

    /// <summary>Gets the gross total.</summary>
    [FixedScaleDecimal(2)]
    public decimal TotalGross { get; init; }

    /// <summary>Gets the paid amount.</summary>
    [FixedScaleDecimal(2)]
    public decimal TotalPaid { get; init; }

    /// <summary>Projects a document.</summary>
    /// <param name="invoice">The document.</param>
    /// <returns>The projection.</returns>
    public static PublicInvoiceDto From(Invoice invoice)
    {
        ArgumentNullException.ThrowIfNull(invoice);
        return new PublicInvoiceDto
        {
            Id = invoice.Id,
            Number = invoice.InvoiceNumber,
            Type = invoice.InvoiceType,
            Status = invoice.Status,
            PaymentStatus = invoice.PaymentStatus,
            ClientId = invoice.ContactId,
            Date = invoice.Date,
            DueDate = invoice.DueDate,
            Currency = invoice.Currency,
            TotalNet = invoice.TotalNet,
            TotalTax = invoice.TotalTax,
            TotalGross = invoice.TotalGross,
            TotalPaid = invoice.TotalPaid,
        };
    }
}
