// <copyright file="ManufacturingWorkCenterShiftConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Manufacturing;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="ManufacturingWorkCenterShift"/>.</summary>
public sealed class ManufacturingWorkCenterShiftConfiguration : IEntityTypeConfiguration<ManufacturingWorkCenterShift>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<ManufacturingWorkCenterShift> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("mfg_work_center_shifts");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.WorkCenterId);
        _ = builder.Property(e => e.Weekday);
        _ = builder.Property(e => e.AvailableHours).HasPrecision(6, 2);
        _ = builder.HasIndex(e => new { e.TenantId, e.WorkCenterId, e.Weekday }).IsUnique().HasFilter("deleted_at IS NULL");
    }
}
