// <copyright file="AssetDisposalConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.AssetManagement;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="AssetDisposal"/> to the Laravel table "eam_asset_disposals".</summary>
public sealed class AssetDisposalConfiguration : IEntityTypeConfiguration<AssetDisposal>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<AssetDisposal> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("eam_asset_disposals");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.AssetId).IsRequired();
        _ = builder.Property(e => e.DisposalNumber).HasMaxLength(60).IsRequired();
        _ = builder.Property(e => e.DisposalType).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.DisposalDate);
        _ = builder.Property(e => e.AssetCostAtDisposal).HasPrecision(15, 2);
        _ = builder.Property(e => e.AccumulatedDepreciationAtDisposal).HasPrecision(15, 2);
        _ = builder.Property(e => e.CarryingAmountAtDisposal).HasPrecision(15, 2);
        _ = builder.Property(e => e.ProceedsAmount).HasPrecision(15, 2);
        _ = builder.Property(e => e.DisposalCosts).HasPrecision(15, 2);
        _ = builder.Property(e => e.GainLossAmount).HasPrecision(15, 2);
        _ = builder.Property(e => e.DisposedPercentage).HasPrecision(7, 4);
        _ = builder.Property(e => e.IsPartial);
        _ = builder.Property(e => e.BuyerContactId);
        _ = builder.Property(e => e.SalesInvoiceId);
        _ = builder.Property(e => e.DisposalDocumentNumber).HasMaxLength(100);
        _ = builder.Property(e => e.FiscalCarryingAmountAtDisposal).HasPrecision(15, 2);
        _ = builder.Property(e => e.FiscalGainLossAmount).HasPrecision(15, 2);
        _ = builder.Property(e => e.FiscalGainSpreadYears);
        _ = builder.Property(e => e.Status).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.JournalEntryId);
        _ = builder.Property(e => e.IsLocked);
        _ = builder.Property(e => e.Reason).HasMaxLength(2000);
        _ = builder.Property(e => e.CompletedAt);
        _ = builder.Property(e => e.MetadataJson);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<ManagedAsset>().WithMany().HasForeignKey(e => e.AssetId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.TenantId, e.DisposalNumber }).IsUnique();
        _ = builder.HasIndex(e => new { e.TenantId, e.AssetId });
    }
}
