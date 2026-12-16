// <copyright file="AnalyticalEntryLineConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.AnalyticalAccounting;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="AnalyticalEntryLine"/> to the Laravel table "analytical_entry_lines".</summary>
public sealed class AnalyticalEntryLineConfiguration : IEntityTypeConfiguration<AnalyticalEntryLine>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<AnalyticalEntryLine> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("analytical_entry_lines");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.AnalyticalEntryId);
        _ = builder.Property(e => e.LineNumber);
        _ = builder.Property(e => e.CostCenterId);
        _ = builder.Property(e => e.ProfitCenterId);
        _ = builder.Property(e => e.ProjectId);
        _ = builder.Property(e => e.ProductLineId);
        _ = builder.Property(e => e.DepartmentId);
        _ = builder.Property(e => e.LocationId);
        _ = builder.Property(e => e.CostElementType).HasMaxLength(24).IsRequired();
        _ = builder.Property(e => e.Amount).HasPrecision(18, 4);
        _ = builder.Property(e => e.SplitPercentage).HasPrecision(9, 4);
        _ = builder.Property(e => e.PostingDate);
        _ = builder.Property(e => e.PeriodKey).HasMaxLength(7).IsRequired();
        _ = builder.Property(e => e.DerivationSource).HasMaxLength(16).IsRequired();
        _ = builder.Property(e => e.DerivationMetaJson).HasColumnName("derivation_meta");
        _ = builder.Property(e => e.GlJournalLineId);
        _ = builder.Property(e => e.InvoiceLineId);
        _ = builder.Property(e => e.ApportionmentStepId);
        _ = builder.Property(e => e.Description).HasMaxLength(255);
        _ = builder.HasIndex(e => e.AnalyticalEntryId);
        _ = builder.HasIndex(e => e.CostCenterId);
        _ = builder.HasIndex(e => e.ProfitCenterId);
        _ = builder.HasIndex(e => e.ProjectId);
        _ = builder.HasIndex(e => e.ProductLineId);
        _ = builder.HasIndex(e => new { e.TenantId, e.PeriodKey, e.CostElementType });
    }
}
