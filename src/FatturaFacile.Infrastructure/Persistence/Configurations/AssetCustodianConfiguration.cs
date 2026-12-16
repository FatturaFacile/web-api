// <copyright file="AssetCustodianConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.AssetManagement;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="AssetCustodian"/> to the Laravel table "eam_asset_custodians".</summary>
public sealed class AssetCustodianConfiguration : IEntityTypeConfiguration<AssetCustodian>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<AssetCustodian> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("eam_asset_custodians");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.AssetId).IsRequired();
        _ = builder.Property(e => e.CustodianUserId).IsRequired();
        _ = builder.Property(e => e.AssignedByUserId);
        _ = builder.Property(e => e.Department).HasMaxLength(100);
        _ = builder.Property(e => e.AssignedAt);
        _ = builder.Property(e => e.ExpectedReturnAt);
        _ = builder.Property(e => e.ReturnedAt);
        _ = builder.Property(e => e.ConditionOnCheckout).HasMaxLength(30);
        _ = builder.Property(e => e.ConditionOnReturn).HasMaxLength(30);
        _ = builder.Property(e => e.Status).HasMaxLength(30).IsRequired();
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<ManagedAsset>().WithMany().HasForeignKey(e => e.AssetId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.TenantId, e.AssetId, e.Status });
    }
}
