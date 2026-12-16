// <copyright file="SalesMarginFactConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Controlling;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>EF Core mapping of <see cref="SalesMarginFact"/>.</summary>
public sealed class SalesMarginFactConfiguration : IEntityTypeConfiguration<SalesMarginFact>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<SalesMarginFact> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("bi_sales_margin_facts");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.PostingDate);
        _ = builder.Property(e => e.FiscalYear);
        _ = builder.Property(e => e.FiscalMonth);
        _ = builder.Property(e => e.DocumentType).HasMaxLength(16).IsRequired();
        _ = builder.Property(e => e.SourceId);
        _ = builder.Property(e => e.ProductId);
        _ = builder.Property(e => e.ProductFamilyId);
        _ = builder.Property(e => e.CustomerId);
        _ = builder.Property(e => e.CountryCode).HasMaxLength(2);
        _ = builder.Property(e => e.RegionCode).HasMaxLength(16);
        _ = builder.Property(e => e.ProvinceCode).HasMaxLength(16);
        _ = builder.Property(e => e.SalesAgentId);
        _ = builder.Property(e => e.ProductionDepartmentId);
        _ = builder.Property(e => e.CostCenterId);
        _ = builder.Property(e => e.JobId);
        _ = builder.Property(e => e.QuantitySold).HasPrecision(18, 4);
        _ = builder.Property(e => e.GrossRevenue).HasPrecision(18, 4);
        _ = builder.Property(e => e.DiscountAmount).HasPrecision(18, 4);
        _ = builder.Property(e => e.NetRevenue).HasPrecision(18, 4);
        _ = builder.Property(e => e.DirectCogsAmount).HasPrecision(18, 4);
        _ = builder.Property(e => e.AllocatedOverheadAmount).HasPrecision(18, 4);
        _ = builder.Property(e => e.CommissionAmount).HasPrecision(18, 4);
        _ = builder.Property(e => e.LogisticsCostAmount).HasPrecision(18, 4);
        _ = builder.Property(e => e.FirstContributionMargin).HasPrecision(18, 4);
        _ = builder.Property(e => e.SecondContributionMargin).HasPrecision(18, 4);
        _ = builder.Property(e => e.FullIndustrialMargin).HasPrecision(18, 4);
        _ = builder.HasIndex(e => new { e.TenantId, e.PostingDate });
        _ = builder.HasIndex(e => new { e.TenantId, e.FiscalYear, e.FiscalMonth });
        _ = builder.HasIndex(e => e.ProductId);
        _ = builder.HasIndex(e => e.CustomerId);
        _ = builder.HasIndex(e => e.CostCenterId);
        _ = builder.HasIndex(e => e.JobId);
    }
}
