// <copyright file="MpsRccpLoadConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.MasterSchedule;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="MpsRccpLoad"/>.</summary>
public sealed class MpsRccpLoadConfiguration : IEntityTypeConfiguration<MpsRccpLoad>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<MpsRccpLoad> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("mps_rccp_loads");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.HorizonId).HasColumnName("mps_planning_horizon_id");
        _ = builder.Property(e => e.WorkCenterId);
        _ = builder.Property(e => e.WorkCenterName).HasMaxLength(255).IsRequired();
        _ = builder.Property(e => e.PeriodStart);
        _ = builder.Property(e => e.PeriodEnd);
        _ = builder.Property(e => e.AvailableHours).HasPrecision(18, 4);
        _ = builder.Property(e => e.RequiredHours).HasPrecision(18, 4);
        _ = builder.Property(e => e.LoadPct).HasPrecision(9, 2);
        _ = builder.Property(e => e.IsOverloaded);
        _ = builder.HasIndex(e => new { e.TenantId, e.HorizonId });
    }
}
