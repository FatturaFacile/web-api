// <copyright file="QmcConditionReadingConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.QualityMaintenance;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="QmcConditionReading"/>.</summary>
public sealed class QmcConditionReadingConfiguration : IEntityTypeConfiguration<QmcConditionReading>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<QmcConditionReading> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("qmc_condition_readings");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.AssetId);
        _ = builder.Property(e => e.RuleId);
        _ = builder.Property(e => e.Value).HasPrecision(18, 6);
        _ = builder.Property(e => e.ReadAt);
        _ = builder.Property(e => e.Status).HasMaxLength(10).IsRequired();
        _ = builder.Property(e => e.WorkOrderId);
        _ = builder.Property(e => e.Source).HasMaxLength(30).IsRequired();
        _ = builder.HasIndex(e => new { e.TenantId, e.AssetId, e.ReadAt });
        _ = builder.HasIndex(e => new { e.TenantId, e.RuleId, e.ReadAt });
    }
}
