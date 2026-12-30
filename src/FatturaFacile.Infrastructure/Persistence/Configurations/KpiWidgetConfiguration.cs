// <copyright file="KpiWidgetConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.KpiDashboards;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="KpiWidget"/>.</summary>
public sealed class KpiWidgetConfiguration : IEntityTypeConfiguration<KpiWidget>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<KpiWidget> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);

        _ = builder.ToTable("kpi_widgets");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.DashboardId);
        _ = builder.Property(e => e.ThresholdRulesJson);
        _ = builder.Property(e => e.SortOrder);
        _ = builder.Property(e => e.GridX);
        _ = builder.Property(e => e.GridY);
        _ = builder.Property(e => e.GridW);
        _ = builder.Property(e => e.GridH);
        _ = builder.Property(e => e.KpiCode).HasMaxLength(48).IsRequired();
        _ = builder.Property(e => e.WidgetType).HasMaxLength(24).IsRequired();
        _ = builder.Property(e => e.DefaultTimeComparison).HasMaxLength(12).IsRequired();
        _ = builder.HasOne<KpiDashboard>().WithMany().HasForeignKey(e => e.DashboardId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.TenantId, e.DashboardId, e.SortOrder });

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
    }
}
