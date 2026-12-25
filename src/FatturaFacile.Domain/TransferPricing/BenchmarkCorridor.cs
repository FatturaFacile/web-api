// <copyright file="BenchmarkCorridor.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.TransferPricing;

/// <summary>The interquartile range of a benchmark study (table "tp_benchmark_corridors"); rows without tenant are shared reference studies.</summary>
public sealed class BenchmarkCorridor : BaseEnterpriseEntity, IGlobalRecordEntity
{
    /// <summary>Gets the owning tenant; <see langword="null"/> for a shared reference study.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the service category.</summary>
    public string ServiceCategory { get; set; } = string.Empty;

    /// <summary>Gets or sets the OECD method.</summary>
    public string TpMethod { get; set; } = string.Empty;

    /// <summary>Gets or sets the profit level indicator.</summary>
    public string ProfitLevelIndicator { get; set; } = string.Empty;

    /// <summary>Gets or sets the fiscal year.</summary>
    public int FiscalYear { get; set; }

    /// <summary>Gets or sets the cross-border axis.</summary>
    public string JurisdictionAxis { get; set; } = "CH_IT";

    /// <summary>Gets or sets the reference of the study.</summary>
    public string StudyReference { get; set; } = string.Empty;

    /// <summary>Gets or sets the number of comparables.</summary>
    public int SampleSize { get; set; }

    /// <summary>Gets or sets the minimum.</summary>
    public decimal MinValue { get; set; }

    /// <summary>Gets or sets the first quartile.</summary>
    public decimal Q1Value { get; set; }

    /// <summary>Gets or sets the median.</summary>
    public decimal MedianValue { get; set; }

    /// <summary>Gets or sets the third quartile.</summary>
    public decimal Q3Value { get; set; }

    /// <summary>Gets or sets the maximum.</summary>
    public decimal MaxValue { get; set; }

    /// <summary>Gets or sets the notes.</summary>
    public string? Notes { get; set; }

    /// <summary>Gets or sets a value indicating whether the study is used.</summary>
    public bool IsActive { get; set; } = true;

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
