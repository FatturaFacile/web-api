// <copyright file="SupplierInvoiceForm.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.SupplierPortals;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.SupplierPortals;

/// <summary>The multipart form of an invoice upload.</summary>
public sealed class SupplierInvoiceForm
{
    /// <summary>Gets or sets the PDF or XML file.</summary>
    [FromForm(Name = "file")]
    public IFormFile? File { get; set; }

    /// <summary>Gets or sets the number.</summary>
    [FromForm(Name = "invoice_number")]
    public string? InvoiceNumber { get; set; }

    /// <summary>Gets or sets the date.</summary>
    [FromForm(Name = "date")]
    public DateOnly? Date { get; set; }

    /// <summary>Gets or sets the due date.</summary>
    [FromForm(Name = "due_date")]
    public DateOnly? DueDate { get; set; }

    /// <summary>Gets or sets the net amount.</summary>
    [FromForm(Name = "total_net")]
    public decimal? TotalNet { get; set; }

    /// <summary>Gets or sets the tax.</summary>
    [FromForm(Name = "total_tax")]
    public decimal? TotalTax { get; set; }

    /// <summary>Gets or sets the total.</summary>
    [FromForm(Name = "total_amount")]
    public decimal? TotalAmount { get; set; }

    /// <summary>Gets or sets the currency.</summary>
    [FromForm(Name = "currency")]
    public string? Currency { get; set; }

    /// <summary>Gets or sets the order.</summary>
    [FromForm(Name = "purchase_order_id")]
    public Guid? PurchaseOrderId { get; set; }

    /// <summary>Gets or sets the shipping notice.</summary>
    [FromForm(Name = "asn_id")]
    public Guid? AsnId { get; set; }

    /// <summary>Gets or sets the notes.</summary>
    [FromForm(Name = "notes")]
    public string? Notes { get; set; }

    /// <summary>Reads the form and its file.</summary>
    /// <param name="form">The form.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The invoice.</returns>
    public static async Task<PortalInvoiceInput> ReadAsync(SupplierInvoiceForm? form, CancellationToken cancellationToken)
    {
        var content = ReadOnlyMemory<byte>.Empty;
        if (form?.File is { Length: > 0 and <= SubmitOwnInvoiceCommandValidator.MaxBytes } file)
        {
            var buffer = new MemoryStream();
            await using (buffer.ConfigureAwait(false))
            {
                await file.CopyToAsync(buffer, cancellationToken).ConfigureAwait(false);
                content = buffer.ToArray();
            }
        }

        return new PortalInvoiceInput(form?.InvoiceNumber, form?.Date, form?.DueDate, form?.TotalNet, form?.TotalTax, form?.TotalAmount ?? 0m, form?.Currency, form?.PurchaseOrderId, form?.AsnId, form?.Notes, form?.File?.FileName, content);
    }
}
