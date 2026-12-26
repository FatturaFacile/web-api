// <copyright file="KpiDashboardConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.KpiDashboards;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="KpiDashboard"/>.</summary>
public sealed class KpiDashboardConfiguration : IEntityTypeConfiguration<KpiDashboard>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<KpiDashboard> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);

        _ = builder.ToTable("kpi_dashboards");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.UserId);
        _ = builder.Property(e => e.GridColumns);
        _ = builder.Property(e => e.GridRowHeight);
        _ = builder.Property(e => e.RefreshIntervalSeconds);
        _ = builder.Property(e => e.IsSystemDefault);
        _ = builder.Property(e => e.Version);
        _ = builder.Property(e => e.RoleCode).HasMaxLength(24).IsRequired();
        _ = builder.Property(e => e.TitleKey).HasMaxLength(96);
        _ = builder.Property(e => e.CustomTitle).HasMaxLength(160);
        _ = builder.HasIndex(e => new { e.TenantId, e.RoleCode, e.UserId });

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
    }
}
