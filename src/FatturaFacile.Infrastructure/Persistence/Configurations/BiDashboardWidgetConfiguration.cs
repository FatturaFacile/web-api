// <copyright file="BiDashboardWidgetConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.BusinessIntelligence;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="BiDashboardWidget"/>.</summary>
public sealed class BiDashboardWidgetConfiguration : IEntityTypeConfiguration<BiDashboardWidget>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<BiDashboardWidget> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);

        _ = builder.ToTable("bi_dashboard_widgets");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.DashboardId);
        _ = builder.Property(e => e.SavedQueryId);
        _ = builder.Property(e => e.Title).HasMaxLength(160).IsRequired();
        _ = builder.Property(e => e.WidgetType).HasMaxLength(10).IsRequired();
        _ = builder.Property(e => e.Dataset).HasMaxLength(40);
        _ = builder.Property(e => e.SpecJson);
        _ = builder.Property(e => e.CalculatedMeasuresJson);
        _ = builder.Property(e => e.ConfigJson);
        _ = builder.Property(e => e.LayoutX);
        _ = builder.Property(e => e.LayoutY);
        _ = builder.Property(e => e.LayoutW);
        _ = builder.Property(e => e.LayoutH);
        _ = builder.HasOne<BiDashboard>().WithMany().HasForeignKey(e => e.DashboardId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.TenantId, e.DashboardId });

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
    }
}
