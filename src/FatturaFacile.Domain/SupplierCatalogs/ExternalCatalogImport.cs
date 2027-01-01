// <copyright file="ExternalCatalogImport.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.SupplierCatalogs;

/// <summary>One run of a supplier price list file.</summary>
public sealed class ExternalCatalogImport : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the supplier id.</summary>
    public Guid SupplierId { get; set; }

    /// <summary>Gets or sets the format.</summary>
    public string Format { get; set; } = CatalogVocabulary.FormatAuto;

    /// <summary>Gets or sets the detected format.</summary>
    public string? DetectedFormat { get; set; }

    /// <summary>Gets or sets the status.</summary>
    public string Status { get; set; } = CatalogVocabulary.ImportPending;

    /// <summary>Gets or sets the file name.</summary>
    public string FileName { get; set; } = string.Empty;

    /// <summary>Gets or sets the file size.</summary>
    public long FileSize { get; set; }

    /// <summary>Gets or sets the charset.</summary>
    public string? Charset { get; set; }

    /// <summary>Gets or sets the currency.</summary>
    public string Currency { get; set; } = "EUR";

    /// <summary>Gets or sets the diff threshold.</summary>
    public decimal DiffThreshold { get; set; }

    /// <summary>Gets or sets the total rows.</summary>
    public int TotalRows { get; set; }

    /// <summary>Gets or sets the processed rows.</summary>
    public int ProcessedRows { get; set; }

    /// <summary>Gets or sets the inserted rows.</summary>
    public int InsertedRows { get; set; }

    /// <summary>Gets or sets the updated rows.</summary>
    public int UpdatedRows { get; set; }

    /// <summary>Gets or sets the skipped rows.</summary>
    public int SkippedRows { get; set; }

    /// <summary>Gets or sets the error rows.</summary>
    public int ErrorRows { get; set; }

    /// <summary>Gets or sets the error log.</summary>
    public string? ErrorLog { get; set; }

    /// <summary>Gets or sets the error summary.</summary>
    public string? ErrorSummary { get; set; }

    /// <summary>Gets or sets the diff report id.</summary>
    public Guid? DiffReportId { get; set; }

    /// <summary>Gets or sets the started at.</summary>
    public DateTime? StartedAt { get; set; }

    /// <summary>Gets or sets the finished at.</summary>
    public DateTime? FinishedAt { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
