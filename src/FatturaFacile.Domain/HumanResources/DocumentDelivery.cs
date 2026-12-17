// <copyright file="DocumentDelivery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.HumanResources;

/// <summary>A document delivered to the vault of an employee.</summary>
public sealed class DocumentDelivery : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Gets the tenant.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the employee.</summary>
    public Guid EmployeeId { get; set; }

    /// <summary>Gets or sets the payslip batch.</summary>
    public Guid? BatchId { get; set; }

    /// <summary>Gets or sets the document type.</summary>
    public string DocumentType { get; set; } = string.Empty;

    /// <summary>Gets or sets the year.</summary>
    public int PeriodYear { get; set; }

    /// <summary>Gets or sets the month.</summary>
    public int? PeriodMonth { get; set; }

    /// <summary>Gets or sets the storage path.</summary>
    public string FilePath { get; set; } = string.Empty;

    /// <summary>Gets or sets the file hash.</summary>
    public string FileHashSha256 { get; set; } = string.Empty;

    /// <summary>Gets or sets the file size.</summary>
    public long FileSizeBytes { get; set; }

    /// <summary>Gets or sets how the employee was matched.</summary>
    public string MatchedIdentifierType { get; set; } = "manual";

    /// <summary>Gets or sets when the document was published.</summary>
    public DateTime? PublishedAt { get; set; }

    /// <summary>Gets or sets when the document was first viewed.</summary>
    public DateTime? ViewedAt { get; set; }

    /// <summary>Gets or sets the address of the first view.</summary>
    public string? ViewedIp { get; set; }

    /// <summary>Gets or sets the user agent of the first view.</summary>
    public string? ViewedUserAgent { get; set; }

    /// <summary>Gets or sets when the document was first downloaded.</summary>
    public DateTime? DownloadedAt { get; set; }

    /// <summary>Gets or sets the address of the first download.</summary>
    public string? DownloadedIp { get; set; }

    /// <summary>Gets or sets the user agent of the first download.</summary>
    public string? DownloadedUserAgent { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
