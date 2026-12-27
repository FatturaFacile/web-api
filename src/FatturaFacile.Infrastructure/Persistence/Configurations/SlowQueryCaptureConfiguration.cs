// <copyright file="SlowQueryCaptureConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Observability;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="SlowQueryCapture"/> to "observability_slow_queries".</summary>
public sealed class SlowQueryCaptureConfiguration : IEntityTypeConfiguration<SlowQueryCapture>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<SlowQueryCapture> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("observability_slow_queries");
        _ = builder.HasKey(e => e.Id);
        _ = builder.Property(e => e.Id).ValueGeneratedNever();
        _ = builder.Property(e => e.Kind).HasMaxLength(16).IsRequired();
        _ = builder.Property(e => e.Fingerprint).HasMaxLength(40).IsRequired();
        _ = builder.Property(e => e.SqlText).HasMaxLength(4000).IsRequired();
        _ = builder.Property(e => e.ConnectionName).HasMaxLength(100);
        _ = builder.Property(e => e.TraceId).HasMaxLength(32);
        _ = builder.Property(e => e.OriginType).HasMaxLength(16);
        _ = builder.Property(e => e.Origin).HasMaxLength(190);
        _ = builder.Property(e => e.PlanStatus).HasMaxLength(16).IsRequired();
        _ = builder.HasIndex(e => e.CapturedAt).HasDatabaseName("obs_slow_captured_idx");
        _ = builder.HasIndex(e => new { e.Fingerprint, e.CapturedAt }).HasDatabaseName("obs_slow_fingerprint_idx");
        _ = builder.HasIndex(e => new { e.TenantId, e.CapturedAt }).HasDatabaseName("obs_slow_tenant_idx");
    }
}
