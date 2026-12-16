// <copyright file="AssetImprovementConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.AssetManagement;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="AssetImprovement"/> to the Laravel table "eam_asset_improvements".</summary>
public sealed class AssetImprovementConfiguration : IEntityTypeConfiguration<AssetImprovement>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<AssetImprovement> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("eam_asset_improvements");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.AssetId).IsRequired();
        _ = builder.Property(e => e.ImprovementNumber).HasMaxLength(60).IsRequired();
        _ = builder.Property(e => e.ImprovementDate);
        _ = builder.Property(e => e.Amount).HasPrecision(15, 2);
        _ = builder.Property(e => e.Description).HasMaxLength(500).IsRequired();
        _ = builder.Property(e => e.SupplierId);
        _ = builder.Property(e => e.PurchaseInvoiceId);
        _ = builder.Property(e => e.PurchaseInvoiceNumber).HasMaxLength(100);
        _ = builder.Property(e => e.ExtendsUsefulLifeMonths);
        _ = builder.Property(e => e.AffectsTaxBook);
        _ = builder.Property(e => e.Status).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.JournalEntryId);
        _ = builder.Property(e => e.MetadataJson);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<ManagedAsset>().WithMany().HasForeignKey(e => e.AssetId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.TenantId, e.ImprovementNumber }).IsUnique();
        _ = builder.HasIndex(e => new { e.TenantId, e.AssetId });
    }
}
