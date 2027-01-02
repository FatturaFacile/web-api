// <copyright file="OrderAttachmentForm.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.SupplierPortals;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.SupplierPortals;

/// <summary>The multipart form that uploads a technical file on a purchase order.</summary>
public sealed class OrderAttachmentForm
{
    /// <summary>Gets or sets the kind.</summary>
    [FromForm(Name = "kind")]
    public string? Kind { get; set; }

    /// <summary>Gets or sets the title.</summary>
    [FromForm(Name = "title")]
    public string? Title { get; set; }

    /// <summary>Gets or sets the order line.</summary>
    [FromForm(Name = "purchase_order_line_id")]
    public Guid? PurchaseOrderLineId { get; set; }

    /// <summary>Gets or sets the file.</summary>
    [FromForm(Name = "file")]
    public IFormFile? File { get; set; }

    /// <summary>Reads the form into the command.</summary>
    /// <param name="orderId">The order.</param>
    /// <param name="form">The form.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static async Task<UploadOrderAttachmentCommand> ToCommandAsync(Guid orderId, OrderAttachmentForm? form, CancellationToken cancellationToken)
    {
        byte[] bytes = [];
        if (form?.File is { Length: > 0 and <= OrderCollaborationRules.MaxAttachmentBytes } file)
        {
            await using var stream = new MemoryStream();
            await file.CopyToAsync(stream, cancellationToken).ConfigureAwait(false);
            bytes = stream.ToArray();
        }

        return new UploadOrderAttachmentCommand(orderId, form?.Kind, form?.Title, form?.PurchaseOrderLineId, form?.File?.FileName, bytes);
    }
}
