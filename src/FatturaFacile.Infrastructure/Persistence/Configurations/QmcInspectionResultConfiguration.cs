// <copyright file="QmcInspectionResultConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.QualityMaintenance;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="QmcInspectionResult"/>.</summary>
public sealed class QmcInspectionResultConfiguration : IEntityTypeConfiguration<QmcInspectionResult>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<QmcInspectionResult> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("qmc_inspection_results");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.InspectionId);
        _ = builder.Property(e => e.PlanItemId);
        _ = builder.Property(e => e.CharacteristicCode).HasMaxLength(60).IsRequired();
        _ = builder.Property(e => e.Name).HasMaxLength(200).IsRequired();
        _ = builder.Property(e => e.InspectionType).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.Unit).HasMaxLength(20);
        _ = builder.Property(e => e.Nominal).HasPrecision(18, 6);
        _ = builder.Property(e => e.Lsl).HasPrecision(18, 6);
        _ = builder.Property(e => e.Usl).HasPrecision(18, 6);
        _ = builder.Property(e => e.WarningMarginPct).HasPrecision(5, 2);
        _ = builder.Property(e => e.Severity).HasMaxLength(10).IsRequired();
        _ = builder.Property(e => e.IsMandatory);
        _ = builder.Property(e => e.MaxDefects);
        _ = builder.Property(e => e.SortOrder);
        _ = builder.Property(e => e.MeasuredValue).HasPrecision(18, 6);
        _ = builder.Property(e => e.DefectCount);
        _ = builder.Property(e => e.QualitativeResult).HasMaxLength(10);
        _ = builder.Property(e => e.Outcome).HasMaxLength(24);
        _ = builder.Property(e => e.InstrumentId);
        _ = builder.Property(e => e.MeasuredAt);
        _ = builder.Property(e => e.Notes).HasMaxLength(2000);
        _ = builder.HasIndex(e => new { e.InspectionId, e.CharacteristicCode }).IsUnique().HasFilter("deleted_at IS NULL");
        _ = builder.HasIndex(e => new { e.TenantId, e.InspectionId });
    }
}
