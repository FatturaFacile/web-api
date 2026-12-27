// <copyright file="MetricSnapshotConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Observability;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="MetricSnapshot"/> to "observability_metric_snapshots".</summary>
public sealed class MetricSnapshotConfiguration : IEntityTypeConfiguration<MetricSnapshot>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<MetricSnapshot> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("observability_metric_snapshots");
        _ = builder.HasKey(e => e.Id);
        _ = builder.Property(e => e.Id).ValueGeneratedNever();
        _ = builder.Property(e => e.DurationBucketsJson).HasMaxLength(400).IsRequired();
        _ = builder.HasIndex(e => e.RecordedAt).HasDatabaseName("obs_snapshot_recorded_idx");
    }
}
