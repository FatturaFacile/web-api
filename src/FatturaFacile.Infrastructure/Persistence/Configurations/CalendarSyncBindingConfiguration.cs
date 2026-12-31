// <copyright file="CalendarSyncBindingConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.CollaborationWorkspace;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="CalendarSyncBinding"/> to "calendar_sync_bindings".</summary>
public sealed class CalendarSyncBindingConfiguration : IEntityTypeConfiguration<CalendarSyncBinding>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<CalendarSyncBinding> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("calendar_sync_bindings");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.UserId);
        _ = builder.Property(e => e.Provider).HasMaxLength(CalendarProviders.MaxLength).IsRequired();
        _ = builder.Property(e => e.ExternalCalendarId).HasMaxLength(CalendarSyncBinding.CalendarMaxLength).IsRequired();
        _ = builder.Property(e => e.ExternalCalendarName).HasMaxLength(CalendarSyncBinding.CalendarMaxLength);
        _ = builder.Property(e => e.SyncDirection).HasMaxLength(CalendarSyncDirections.MaxLength).IsRequired();
        _ = builder.Property(e => e.ProtectedDeltaToken).HasColumnName("delta_sync_token");
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.TenantId, e.UserId });
        _ = builder.HasIndex(e => new { e.TenantId, e.Provider });
    }
}
