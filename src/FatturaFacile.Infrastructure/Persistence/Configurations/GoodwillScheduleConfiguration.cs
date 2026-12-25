// <copyright file="GoodwillScheduleConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.GroupConsolidation;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="GoodwillSchedule"/> to "cons_goodwill_schedules".</summary>
public sealed class GoodwillScheduleConfiguration : IEntityTypeConfiguration<GoodwillSchedule>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<GoodwillSchedule> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("cons_goodwill_schedules");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.PerimeterId);
        _ = builder.Property(e => e.NodeId);
        _ = builder.Property(e => e.FiscalYear);
        _ = builder.Property(e => e.Kind).HasMaxLength(10).IsRequired();
        _ = builder.Property(e => e.ImpairmentReason).HasMaxLength(255);
        _ = builder.Property(e => e.InitialDifference).HasPrecision(18, 4);
        _ = builder.Property(e => e.FairValueStepup).HasPrecision(18, 4);
        _ = builder.Property(e => e.Opening).HasPrecision(18, 4);
        _ = builder.Property(e => e.Amortization).HasPrecision(18, 4);
        _ = builder.Property(e => e.Impairment).HasPrecision(18, 4);
        _ = builder.Property(e => e.AccumulatedAmortization).HasPrecision(18, 4);
        _ = builder.Property(e => e.NetBookValue).HasPrecision(18, 4);
        _ = builder.HasOne<GroupPerimeter>().WithMany().HasForeignKey(e => e.PerimeterId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.TenantId, e.PerimeterId, e.NodeId });
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
    }
}
