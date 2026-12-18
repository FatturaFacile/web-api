// <copyright file="PayslipSplitBatch.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.HumanResources;

/// <summary>A cumulative payroll PDF split into one delivery per employee.</summary>
public sealed class PayslipSplitBatch : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Gets the tenant.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the legal entity.</summary>
    public Guid? LegalEntityId { get; set; }

    /// <summary>Gets or sets who uploaded the file.</summary>
    public Guid? UploadedByUserId { get; set; }

    /// <summary>Gets or sets the name of the uploaded file.</summary>
    public string OriginalFilename { get; set; } = string.Empty;

    /// <summary>Gets or sets the storage path of the uploaded file.</summary>
    public string SourcePath { get; set; } = string.Empty;

    /// <summary>Gets or sets the document type.</summary>
    public string DocumentType { get; set; } = string.Empty;

    /// <summary>Gets or sets the year.</summary>
    public int PeriodYear { get; set; }

    /// <summary>Gets or sets the month.</summary>
    public int? PeriodMonth { get; set; }

    /// <summary>Gets or sets the status, see <see cref="PayslipBatchStatuses"/>.</summary>
    public string Status { get; set; } = PayslipBatchStatuses.Completed;

    /// <summary>Gets or sets the number of pages of the file.</summary>
    public int TotalPages { get; set; }

    /// <summary>Gets or sets the number of pages delivered.</summary>
    public int MatchedPages { get; set; }

    /// <summary>Gets or sets the number of pages still to assign.</summary>
    public int UnmatchedPages { get; set; }

    /// <summary>Gets or sets the protected report of the pages still to assign.</summary>
    public string? UnmatchedReport { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
