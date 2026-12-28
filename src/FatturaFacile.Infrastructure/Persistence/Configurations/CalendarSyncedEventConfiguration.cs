// <copyright file="CalendarSyncedEventConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.CollaborationWorkspace;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="CalendarSyncedEvent"/>.</summary>
public sealed class CalendarSyncedEventConfiguration : IEntityTypeConfiguration<CalendarSyncedEvent>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<CalendarSyncedEvent> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("calendar_synced_event_mappings");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.BindingId);
        _ = builder.Property(e => e.EntityType).HasColumnName("erp_entity_type").HasMaxLength(CalendarSyncedEvent.EntityTypeMaxLength).IsRequired();
        _ = builder.Property(e => e.EntityId).HasColumnName("erp_entity_id");
        _ = builder.Property(e => e.ExternalEventId).HasMaxLength(CalendarSyncedEvent.ExternalEventMaxLength).IsRequired();
        _ = builder.Property(e => e.ExternalEtag).HasMaxLength(CalendarSyncedEvent.ExternalEventMaxLength);
        _ = builder.Property(e => e.LastSyncedHash).HasMaxLength(80).IsRequired();
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.BindingId, e.EntityType, e.EntityId }).IsUnique().HasFilter("deleted_at IS NULL");
    }
}
