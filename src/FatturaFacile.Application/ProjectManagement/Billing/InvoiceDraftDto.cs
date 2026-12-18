// <copyright file="InvoiceDraftDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.ProjectManagement.Billing;

/// <summary>The invoice a project billing produced.</summary>
public sealed record InvoiceDraftDto
{
    /// <summary>Gets the invoice.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the invoice number.</summary>
    public string InvoiceNumber { get; init; } = string.Empty;

    /// <summary>Gets the status.</summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>Gets the project.</summary>
    public Guid ProjectId { get; init; }

    /// <summary>Gets the customer.</summary>
    public Guid ContactId { get; init; }

    /// <summary>Gets the net total.</summary>
    public decimal TotalNet { get; init; }

    /// <summary>Gets the tax total.</summary>
    public decimal TotalTax { get; init; }

    /// <summary>Gets the gross total.</summary>
    public decimal TotalGross { get; init; }

    /// <summary>Describes an invoice.</summary>
    /// <param name="invoice">The invoice.</param>
    /// <param name="projectId">The project.</param>
    /// <returns>The description.</returns>
    public static InvoiceDraftDto From(Invoice invoice, Guid projectId)
    {
        ArgumentNullException.ThrowIfNull(invoice);
        return new InvoiceDraftDto
        {
            Id = invoice.Id,
            InvoiceNumber = invoice.InvoiceNumber,
            Status = invoice.Status,
            ProjectId = projectId,
            ContactId = invoice.ContactId,
            TotalNet = invoice.TotalNet,
            TotalTax = invoice.TotalTax,
            TotalGross = invoice.TotalGross,
        };
    }
}
