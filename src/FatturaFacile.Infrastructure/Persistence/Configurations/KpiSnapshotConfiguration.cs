// <copyright file="KpiSnapshotConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Analytics;
using FatturaFacile.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="KpiSnapshot"/>.</summary>
public sealed class KpiSnapshotConfiguration : IEntityTypeConfiguration<KpiSnapshot>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<KpiSnapshot> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);

        _ = builder.ToTable("analytics_kpi_snapshots");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(s => s.TenantId);
        _ = builder.Property(s => s.KpiKey).HasMaxLength(40).IsRequired();
        _ = builder.Property(s => s.SnapshotDate);
        _ = builder.Property(s => s.PeriodFrom);
        _ = builder.Property(s => s.PeriodTo);
        _ = builder.Property(s => s.Value).HasMaxLength(40);
        _ = builder.Property(s => s.DetailsJson);
        _ = builder.Property(s => s.ComputedAt);

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(s => s.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(s => new { s.TenantId, s.KpiKey, s.SnapshotDate }).IsUnique();
    }
}
