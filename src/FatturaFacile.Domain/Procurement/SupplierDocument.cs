// <copyright file="SupplierDocument.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Procurement;

/// <summary>
/// A qualification document of a supplier (table "supplier_documents"): a certificate, a DURC, an insurance policy.
/// </summary>
/// <param name="supplierId">The supplier.</param>
/// <param name="documentType">The type of the document.</param>
public sealed class SupplierDocument(Guid supplierId, string documentType) : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>
    /// The maximum length of the type of the document.
    /// </summary>
    public const int TypeMaxLength = 50;

    /// <summary>
    /// The maximum length of the reference.
    /// </summary>
    public const int ReferenceMaxLength = 150;

    /// <summary>
    /// The maximum length of the notes a request may send.
    /// </summary>
    public const int NotesMaxLength = 2000;

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets the supplier.
    /// </summary>
    public Guid SupplierId { get; } = supplierId;

    /// <summary>
    /// Gets the type of the document.
    /// </summary>
    public string DocumentType { get; private set; } = CatalogText.Required(documentType, TypeMaxLength, nameof(documentType));

    /// <summary>
    /// Gets the reference (a certificate number).
    /// </summary>
    public string? Reference { get; private set; }

    /// <summary>
    /// Gets the day the document was issued.
    /// </summary>
    public DateOnly? IssuedAt { get; private set; }

    /// <summary>
    /// Gets the day the document expires.
    /// </summary>
    public DateOnly? ExpiresAt { get; private set; }

    /// <summary>
    /// Gets a value indicating whether the supplier cannot be qualified without a valid copy of the document.
    /// </summary>
    public bool IsMandatory { get; private set; }

    /// <summary>
    /// Gets the stored file of the document.
    /// </summary>
    public Guid? AttachmentId { get; private set; }

    /// <summary>
    /// Gets the notes.
    /// </summary>
    public string? Notes { get; private set; }

    /// <summary>Gets the country the certificate was issued in.</summary>
    public string? CountryCode { get; private set; }

    /// <summary>Gets the authority that issued the certificate.</summary>
    public string? IssuingAuthority { get; private set; }

    /// <summary>Gets a value indicating whether an invalid copy blocks orders and payments.</summary>
    public bool IsBlocking { get; private set; }

    /// <summary>Gets the verification status (pending, verified or rejected).</summary>
    public string VerificationStatus { get; private set; } = "pending";

    /// <summary>Gets who verified the document.</summary>
    public Guid? VerifiedBy { get; private set; }

    /// <summary>Gets when the document was verified.</summary>
    public DateTime? VerifiedAt { get; private set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>
    /// Describes the document.
    /// </summary>
    /// <param name="reference">The reference, or <see langword="null"/>.</param>
    /// <param name="issuedAt">The issue day, or <see langword="null"/>.</param>
    /// <param name="expiresAt">The expiry day, or <see langword="null"/>.</param>
    /// <param name="isMandatory">Whether the document is mandatory.</param>
    /// <param name="attachmentId">The stored file, or <see langword="null"/>.</param>
    /// <param name="notes">The notes, or <see langword="null"/>.</param>
    public void Describe(string? reference, DateOnly? issuedAt, DateOnly? expiresAt, bool isMandatory, Guid? attachmentId, string? notes)
    {
        Reference = CatalogText.Optional(reference, ReferenceMaxLength, nameof(reference));
        IssuedAt = issuedAt;
        ExpiresAt = expiresAt;
        IsMandatory = isMandatory;
        AttachmentId = attachmentId;
        Notes = CatalogText.Optional(notes, NotesMaxLength, nameof(notes));
    }

    /// <summary>Changes the type of the document.</summary>
    /// <param name="documentType">The type.</param>
    public void Retype(string documentType) => DocumentType = CatalogText.Required(documentType, TypeMaxLength, nameof(documentType));

    /// <summary>Records the certificate data of the supplier master.</summary>
    /// <param name="countryCode">The country, or <see langword="null"/>.</param>
    /// <param name="issuingAuthority">The authority, or <see langword="null"/>.</param>
    /// <param name="isBlocking">Whether an invalid copy blocks orders and payments.</param>
    public void Certify(string? countryCode, string? issuingAuthority, bool isBlocking)
    {
        CountryCode = countryCode;
        IssuingAuthority = issuingAuthority;
        IsBlocking = isBlocking;
    }

    /// <summary>Records the verification by the company; "pending" clears it.</summary>
    /// <param name="status">The status.</param>
    /// <param name="by">Who verified it.</param>
    /// <param name="at">When.</param>
    public void Verify(string status, Guid? by, DateTime? at)
    {
        VerificationStatus = status;
        VerifiedBy = by;
        VerifiedAt = at;
    }

    /// <summary>
    /// Determines whether the document is expired on a day.
    /// </summary>
    /// <param name="onDate">The day.</param>
    /// <returns><see langword="true"/> when the document has an expiry day before <paramref name="onDate"/>.</returns>
    public bool IsExpired(DateOnly onDate) => ExpiresAt is { } expiry && expiry < onDate;
}
