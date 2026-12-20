// <copyright file="PreservationItem.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.DocumentTrust;

/// <summary>A document kept in a preservation package, with the hash that proves it was not changed.</summary>
public sealed class PreservationItem : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the package.</summary>
    public Guid PackageId { get; set; }

    /// <summary>Gets or sets the position of the item in the package, from 1.</summary>
    public int Sequence { get; set; }

    /// <summary>Gets or sets the class of document, one of <see cref="PreservationDocumentClasses"/>.</summary>
    public string DocumentClass { get; set; } = string.Empty;

    /// <summary>Gets or sets the kind of record the document comes from.</summary>
    public string SourceType { get; set; } = string.Empty;

    /// <summary>Gets or sets the record the document comes from.</summary>
    public Guid SourceId { get; set; }

    /// <summary>Gets or sets the file name.</summary>
    public string FileName { get; set; } = string.Empty;

    /// <summary>Gets or sets the MIME type.</summary>
    public string? MimeType { get; set; }

    /// <summary>Gets or sets the size of the file, in bytes.</summary>
    public long SizeBytes { get; set; }

    /// <summary>Gets or sets the SHA-256 of the file, in lower case hexadecimal.</summary>
    public string Sha256 { get; set; } = string.Empty;

    /// <summary>Gets or sets where the preserved copy lives in the vault, relative to it.</summary>
    public string StoragePath { get; set; } = string.Empty;

    /// <summary>Gets or sets the type of the document.</summary>
    public string? DocumentType { get; set; }

    /// <summary>Gets or sets the date of the document.</summary>
    public DateOnly? DocumentDate { get; set; }

    /// <summary>Gets or sets the number of the document.</summary>
    public string? DocumentNumber { get; set; }

    /// <summary>Gets or sets the name of the counterpart.</summary>
    public string? CounterpartName { get; set; }

    /// <summary>Gets or sets the VAT number of the counterpart.</summary>
    public string? CounterpartVatNumber { get; set; }

    /// <summary>Gets or sets the VAT number of the company.</summary>
    public string? OwnVatNumber { get; set; }

    /// <summary>Gets or sets the metadata of the document, as a JSON object.</summary>
    public string MetadataJson { get; set; } = "{}";

    /// <summary>Sets the company that owns the row.</summary>
    /// <param name="tenantId">The company.</param>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
