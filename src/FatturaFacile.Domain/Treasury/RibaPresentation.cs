// <copyright file="RibaPresentation.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Treasury;

/// <summary>
/// The presentation of a Ri.Ba. batch to the bank: the SIA code of the creditor and the CBI flat file frozen at the export, table
/// "riba_presentations" (Laravel "RibaPresentation"). One per payment batch whose method is Ri.Ba.
/// </summary>
public sealed class RibaPresentation : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>The length of the SIA code.</summary>
    public const int SiaCodeLength = 5;

    /// <summary>The longest file name.</summary>
    public const int FileNameMaxLength = 60;

    /// <summary>
    /// Initializes a new instance of the <see cref="RibaPresentation"/> class.
    /// </summary>
    /// <param name="paymentBatchId">The payment batch.</param>
    /// <param name="siaCode">The SIA code of the creditor (five letters or digits).</param>
    public RibaPresentation(Guid paymentBatchId, string siaCode)
    {
        PaymentBatchId = paymentBatchId;
        SiaCode = CatalogText.Required(siaCode, SiaCodeLength, nameof(siaCode)).ToUpperInvariant();
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="RibaPresentation"/> class for the persistence layer.
    /// </summary>
    private RibaPresentation()
    {
        SiaCode = string.Empty;
    }

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets the payment batch.</summary>
    public Guid PaymentBatchId { get; }

    /// <summary>Gets the SIA code of the creditor.</summary>
    public string SiaCode { get; }

    /// <summary>Gets the name of the file, or <see langword="null"/> before the export.</summary>
    public string? FileName { get; private set; }

    /// <summary>Gets the CBI flat file frozen at the export, or <see langword="null"/> before it.</summary>
    public string? FlatFile { get; private set; }

    /// <summary>Gets the SHA-256 of the file.</summary>
    public string? FileSha256 { get; private set; }

    /// <summary>Gets when the file was exported.</summary>
    public DateTime? ExportedAt { get; private set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>
    /// Freezes the flat file given to the bank.
    /// </summary>
    /// <param name="fileName">The name of the file.</param>
    /// <param name="flatFile">The file.</param>
    /// <param name="sha256">The SHA-256 of the file.</param>
    /// <param name="at">When the file is exported.</param>
    public void Export(string fileName, string flatFile, string sha256, DateTime at)
    {
        FileName = CatalogText.Required(fileName, FileNameMaxLength, nameof(fileName));
        // Fixed width records: trimming would cut the leading blank of the first one and the trailing ones of the last
        ArgumentException.ThrowIfNullOrWhiteSpace(flatFile);
        FlatFile = flatFile;
        FileSha256 = CatalogText.Required(sha256, 64, nameof(sha256));
        ExportedAt = at;
    }
}
