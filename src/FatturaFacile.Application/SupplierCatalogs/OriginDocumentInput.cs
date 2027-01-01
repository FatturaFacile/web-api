// <copyright file="OriginDocumentInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SupplierCatalogs;

/// <summary>The fields of a proof of origin.</summary>
public sealed class OriginDocumentInput
{
    /// <summary>Gets or sets the supplier id.</summary>
    public Guid? SupplierId { get; set; }

    /// <summary>Gets or sets the document type.</summary>
    public string? DocumentType { get; set; }

    /// <summary>Gets or sets the number.</summary>
    public string? Number { get; set; }

    /// <summary>Gets or sets the issue date.</summary>
    public DateOnly? IssueDate { get; set; }

    /// <summary>Gets or sets the valid until.</summary>
    public DateOnly? ValidUntil { get; set; }

    /// <summary>Gets or sets the issuing authority.</summary>
    public string? IssuingAuthority { get; set; }

    /// <summary>Gets or sets the agreement code.</summary>
    public string? AgreementCode { get; set; }

    /// <summary>Gets or sets the status.</summary>
    public string? Status { get; set; }

    /// <summary>Gets or sets the notes.</summary>
    public string? Notes { get; set; }

    /// <summary>Gets or sets the item ids.</summary>
    public IReadOnlyList<Guid>? ItemIds { get; set; }

    /// <summary>Gets or sets the file.</summary>
    public OriginFileInput? File { get; set; }
}
