// <copyright file="DashboardLayoutConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Dashboard;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="DashboardLayout"/> to the Laravel table "dashboard_layouts".
/// </summary>
public sealed class DashboardLayoutConfiguration : IEntityTypeConfiguration<DashboardLayout>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<DashboardLayout> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("dashboard_layouts");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.UserId).IsRequired();
        _ = builder.Property(e => e.Name).HasMaxLength(DashboardLayout.NameMaxLength).IsRequired();
        _ = builder.Property(e => e.IsDefault);
        _ = builder.Property(e => e.WidgetsLayoutJson).HasColumnName("widgets_layout").IsRequired();
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.TenantId, e.UserId, e.IsDefault }).IsUnique().HasFilter("deleted_at IS NULL");
    }
}
