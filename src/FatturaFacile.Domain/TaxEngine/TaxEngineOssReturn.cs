// <copyright file="TaxEngineOssReturn.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.TaxEngine;

/// <summary>A quarterly OSS / IOSS return ("tax_engine_oss_returns").</summary>
public sealed class TaxEngineOssReturn : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the scheme, see <see cref="OssRegimeTypes"/>.</summary>
    public string RegimeType { get; set; } = OssRegimeTypes.OssUnion;

    /// <summary>Gets or sets the quarter, like "2026-Q1".</summary>
    public string QuarterPeriod { get; set; } = string.Empty;

    /// <summary>Gets or sets the first day.</summary>
    public DateOnly PeriodStartDate { get; set; }

    /// <summary>Gets or sets the last day.</summary>
    public DateOnly PeriodEndDate { get; set; }

    /// <summary>Gets or sets the Member State of identification.</summary>
    public string MemberStateOfIdentification { get; set; } = "IT";

    /// <summary>Gets or sets the status, see <see cref="OssReturnStatuses"/>.</summary>
    public string Status { get; set; } = OssReturnStatuses.Draft;

    /// <summary>Gets or sets the total taxable base in euro.</summary>
    public decimal TotalTaxableBaseEur { get; set; }

    /// <summary>Gets or sets the total VAT due in euro.</summary>
    public decimal TotalOssVatPayableEur { get; set; }

    /// <summary>Gets or sets the number of ledger lines declared.</summary>
    public int TransactionCount { get; set; }

    /// <summary>Gets or sets the exported XML file.</summary>
    public Guid? ExportedXmlFileId { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
