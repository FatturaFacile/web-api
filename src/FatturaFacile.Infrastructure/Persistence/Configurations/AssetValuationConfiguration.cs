// <copyright file="AssetValuationConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.AssetManagement;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="AssetValuation"/> to the Laravel table "eam_asset_valuations".</summary>
public sealed class AssetValuationConfiguration : IEntityTypeConfiguration<AssetValuation>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<AssetValuation> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("eam_asset_valuations");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.AssetId).IsRequired();
        _ = builder.Property(e => e.ValuationNumber).HasMaxLength(60).IsRequired();
        _ = builder.Property(e => e.ValuationType).HasMaxLength(40).IsRequired();
        _ = builder.Property(e => e.ValuationDate);
        _ = builder.Property(e => e.CarryingAmountBefore).HasPrecision(15, 2);
        _ = builder.Property(e => e.FairValue).HasPrecision(15, 2);
        _ = builder.Property(e => e.ValueInUse).HasPrecision(15, 2);
        _ = builder.Property(e => e.RecoverableAmount).HasPrecision(15, 2);
        _ = builder.Property(e => e.AdjustmentAmount).HasPrecision(15, 2);
        _ = builder.Property(e => e.RevaluationReserveDelta).HasPrecision(15, 2);
        _ = builder.Property(e => e.ImpairmentLossAmount).HasPrecision(15, 2);
        _ = builder.Property(e => e.CarryingAmountAfter).HasPrecision(15, 2);
        _ = builder.Property(e => e.Status).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.JournalEntryId);
        _ = builder.Property(e => e.IsLocked);
        _ = builder.Property(e => e.AppraiserName).HasMaxLength(150);
        _ = builder.Property(e => e.Reason).HasMaxLength(2000);
        _ = builder.Property(e => e.MetadataJson);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<ManagedAsset>().WithMany().HasForeignKey(e => e.AssetId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.TenantId, e.ValuationNumber }).IsUnique();
        _ = builder.HasIndex(e => new { e.TenantId, e.AssetId });
    }
}
