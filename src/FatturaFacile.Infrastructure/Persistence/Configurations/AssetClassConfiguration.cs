// <copyright file="AssetClassConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.AssetManagement;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="AssetClass"/> to the Laravel table "eam_asset_classes".</summary>
public sealed class AssetClassConfiguration : IEntityTypeConfiguration<AssetClass>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<AssetClass> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("eam_asset_classes");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.Code).HasMaxLength(60).IsRequired();
        _ = builder.Property(e => e.Name).HasMaxLength(150).IsRequired();
        _ = builder.Property(e => e.Criticality).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.DefaultMaintenanceIntervalDays);
        _ = builder.Property(e => e.RequiresCustodian);
        _ = builder.Property(e => e.RequiresCalibration);
        _ = builder.Property(e => e.IsActive);
        _ = builder.Property(e => e.TranslationsJson);
        _ = builder.Property(e => e.TechnicalSchemaJson);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.TenantId, e.Code }).IsUnique();
    }
}
