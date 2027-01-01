// <copyright file="SupplierDocumentForm.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.SupplierPortals;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.SupplierPortals;

/// <summary>The multipart form of a document.</summary>
public sealed class SupplierDocumentForm
{
    /// <summary>Gets or sets the supplier, ignored for a supplier session.</summary>
    [FromForm(Name = "supplier_id")]
    public Guid? SupplierId { get; set; }

    /// <summary>Gets or sets the requirement.</summary>
    [FromForm(Name = "requirement_id")]
    public Guid? RequirementId { get; set; }

    /// <summary>Gets or sets the reference.</summary>
    [FromForm(Name = "reference")]
    public string? Reference { get; set; }

    /// <summary>Gets or sets the issue date.</summary>
    [FromForm(Name = "issued_at")]
    public DateOnly? IssuedAt { get; set; }

    /// <summary>Gets or sets the expiry date.</summary>
    [FromForm(Name = "expires_at")]
    public DateOnly? ExpiresAt { get; set; }

    /// <summary>Gets or sets the notes.</summary>
    [FromForm(Name = "notes")]
    public string? Notes { get; set; }

    /// <summary>Gets or sets the file.</summary>
    [FromForm(Name = "file")]
    public IFormFile? File { get; set; }

    /// <summary>Reads the document, stopping above the size limit.</summary>
    /// <param name="form">The form.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The document.</returns>
    public static Task<DocumentContent> ReadAsync(SupplierDocumentForm? form, CancellationToken cancellationToken) =>
        (form ?? new SupplierDocumentForm()).ReadCoreAsync(cancellationToken);

    private async Task<DocumentContent> ReadCoreAsync(CancellationToken cancellationToken)
    {
        byte[] bytes = [];
        if (File is { Length: > 0 and <= SupplierDocumentIntake.MaxBytes })
        {
            await using var stream = new MemoryStream();
            await File.CopyToAsync(stream, cancellationToken).ConfigureAwait(false);
            bytes = stream.ToArray();
        }
        else if (File is { Length: > SupplierDocumentIntake.MaxBytes })
        {
            throw SupplierPortalErrors.Invalid("file_too_large", "file", "The file is too large.");
        }

        return new DocumentContent(RequirementId ?? Guid.Empty, Reference, IssuedAt, ExpiresAt, Notes, bytes, File?.FileName);
    }
}
