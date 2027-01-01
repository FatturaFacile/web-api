// <copyright file="OriginDocumentForm.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using FatturaFacile.Application.SupplierCatalogs;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.SupplierCatalogs;

/// <summary>The multipart form of a proof of origin.</summary>
public sealed class OriginDocumentForm
{
    /// <summary>Gets or sets the supplier id.</summary>
    [FromForm(Name = "supplier_id")]
    public Guid? SupplierId { get; set; }

    /// <summary>Gets or sets the document type.</summary>
    [FromForm(Name = "document_type")]
    public string? DocumentType { get; set; }

    /// <summary>Gets or sets the number.</summary>
    [FromForm(Name = "number")]
    public string? Number { get; set; }

    /// <summary>Gets or sets the issue date.</summary>
    [FromForm(Name = "issue_date")]
    public DateOnly? IssueDate { get; set; }

    /// <summary>Gets or sets the valid until.</summary>
    [FromForm(Name = "valid_until")]
    public DateOnly? ValidUntil { get; set; }

    /// <summary>Gets or sets the issuing authority.</summary>
    [FromForm(Name = "issuing_authority")]
    public string? IssuingAuthority { get; set; }

    /// <summary>Gets or sets the agreement code.</summary>
    [FromForm(Name = "agreement_code")]
    public string? AgreementCode { get; set; }

    /// <summary>Gets or sets the status.</summary>
    [FromForm(Name = "status")]
    public string? Status { get; set; }

    /// <summary>Gets or sets the notes.</summary>
    [FromForm(Name = "notes")]
    public string? Notes { get; set; }

    /// <summary>Gets or sets the item ids.</summary>
    [FromForm(Name = "item_ids")]
    [SuppressMessage("Usage", "CA2227:Collection properties should be read only", Justification = "Bound from the form.")]
    public IList<Guid>? ItemIds { get; set; }

    /// <summary>Gets or sets the file.</summary>
    [FromForm(Name = "file")]
    public IFormFile? File { get; set; }

    /// <summary>Runs the to input async operation.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result of the to input async operation.</returns>
    public async Task<OriginDocumentInput> ToInputAsync(CancellationToken cancellationToken) => new()
    {
        SupplierId = SupplierId,
        DocumentType = DocumentType,
        Number = Number,
        IssueDate = IssueDate,
        ValidUntil = ValidUntil,
        IssuingAuthority = IssuingAuthority,
        AgreementCode = AgreementCode,
        Status = Status,
        Notes = Notes,
        ItemIds = ItemIds is { Count: > 0 } ? [.. ItemIds] : null,
        File = File is null ? null : new OriginFileInput(File.FileName, await SupplierCatalogHttp.ReadBytesAsync(File, cancellationToken).ConfigureAwait(false)),
    };
}
