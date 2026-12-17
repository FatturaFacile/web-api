// <copyright file="ManufacturingMesSyncEntryConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Manufacturing;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="ManufacturingMesSyncEntry"/>.</summary>
public sealed class ManufacturingMesSyncEntryConfiguration : IEntityTypeConfiguration<ManufacturingMesSyncEntry>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<ManufacturingMesSyncEntry> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("mfg_mes_sync_entries");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.Resource).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.EntityId);
        _ = builder.Property(e => e.Seq).IsConcurrencyToken();
        _ = builder.Property(e => e.Removed);
        _ = builder.Property(e => e.Payload).IsRequired();
        _ = builder.Property(e => e.ChangedAt);
        _ = builder.Property(e => e.EffectiveFrom);
        _ = builder.HasIndex(e => new { e.TenantId, e.Resource, e.EntityId }).IsUnique();
        _ = builder.HasIndex(e => new { e.TenantId, e.Seq }).IsUnique();
    }
}
