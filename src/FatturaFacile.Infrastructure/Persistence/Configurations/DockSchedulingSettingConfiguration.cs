// <copyright file="DockSchedulingSettingConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.DockScheduling;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="DockSchedulingSetting"/>.</summary>
public sealed class DockSchedulingSettingConfiguration : IEntityTypeConfiguration<DockSchedulingSetting>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<DockSchedulingSetting> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("dock_scheduling_settings");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.GracePeriodMinutes);
        _ = builder.Property(e => e.LateArrivalToleranceMinutes);
        _ = builder.Property(e => e.BookingLinkTtlHours);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => e.TenantId);
    }
}
