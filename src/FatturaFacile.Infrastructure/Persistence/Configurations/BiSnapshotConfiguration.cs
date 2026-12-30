// <copyright file="BiSnapshotConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.BusinessIntelligence;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="BiSnapshot"/>.</summary>
public sealed class BiSnapshotConfiguration : IEntityTypeConfiguration<BiSnapshot>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<BiSnapshot> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);

        _ = builder.ToTable("bi_snapshots");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.SourceType).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.SourceId);
        _ = builder.Property(e => e.TakenBy);
        _ = builder.Property(e => e.TakenOn);
        _ = builder.Property(e => e.Trigger).HasMaxLength(10).IsRequired();
        _ = builder.Property(e => e.Status).HasMaxLength(10).IsRequired();
        _ = builder.Property(e => e.Error).HasMaxLength(2000);
        _ = builder.Property(e => e.RowCount);
        _ = builder.Property(e => e.PayloadJson);
        _ = builder.HasIndex(e => new { e.TenantId, e.SourceType, e.SourceId });

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
    }
}
