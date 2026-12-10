// <copyright file="WorkSiteConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Mobile;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps the geofenced work sites (table "work_sites").
/// </summary>
public sealed class WorkSiteConfiguration : IEntityTypeConfiguration<WorkSite>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<WorkSite> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("work_sites");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.Name).HasMaxLength(WorkSite.NameMaxLength).IsRequired();
        _ = builder.Property(e => e.Latitude).HasPrecision(10, 7);
        _ = builder.Property(e => e.Longitude).HasPrecision(10, 7);
        _ = builder.Property(e => e.RadiusMeters);
        _ = builder.Property(e => e.IsActive);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.TenantId, e.IsActive }).HasDatabaseName("ws_tenant_active_idx");
    }
}
