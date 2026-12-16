// <copyright file="AssetCategoryConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.AssetManagement;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="AssetCategory"/> to the Laravel table "eam_asset_categories".</summary>
public sealed class AssetCategoryConfiguration : IEntityTypeConfiguration<AssetCategory>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<AssetCategory> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("eam_asset_categories");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.CompanyId);
        _ = builder.Property(e => e.ParentId);
        _ = builder.Property(e => e.Code).HasMaxLength(60).IsRequired();
        _ = builder.Property(e => e.Name).HasMaxLength(150).IsRequired();
        _ = builder.Property(e => e.AssetType).HasMaxLength(40).IsRequired();
        _ = builder.Property(e => e.DepreciationMethod).HasMaxLength(50).IsRequired();
        _ = builder.Property(e => e.UsefulLifeYears);
        _ = builder.Property(e => e.UsefulLifeMonths);
        _ = builder.Property(e => e.StatutoryRatePercent).HasPrecision(6, 2);
        _ = builder.Property(e => e.SalvageValuePercent).HasPrecision(6, 2);
        _ = builder.Property(e => e.ProRataConvention).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.DecliningBalanceFactor).HasPrecision(6, 4);
        _ = builder.Property(e => e.FiscalDepreciationMethod).HasMaxLength(50);
        _ = builder.Property(e => e.FiscalRatePercent).HasPrecision(7, 4);
        _ = builder.Property(e => e.FiscalUsefulLifeYears);
        _ = builder.Property(e => e.FiscalProRataConvention).HasMaxLength(20);
        _ = builder.Property(e => e.RateReference).HasMaxLength(500);
        _ = builder.Property(e => e.GlAssetAccountCode).HasMaxLength(50).IsRequired();
        _ = builder.Property(e => e.GlAccumulatedDepreciationCode).HasMaxLength(50).IsRequired();
        _ = builder.Property(e => e.GlDepreciationExpenseCode).HasMaxLength(50).IsRequired();
        _ = builder.Property(e => e.GlImpairmentAccountCode).HasMaxLength(50).IsRequired();
        _ = builder.Property(e => e.GlRevaluationReserveCode).HasMaxLength(50).IsRequired();
        _ = builder.Property(e => e.GlDisposalGainLossCode).HasMaxLength(50).IsRequired();
        _ = builder.Property(e => e.GlDisposalLossCode).HasMaxLength(50);
        _ = builder.Property(e => e.GlDisposalProceedsCode).HasMaxLength(50);
        _ = builder.Property(e => e.GlClearingAccountCode).HasMaxLength(50).IsRequired();
        _ = builder.Property(e => e.IsDepreciable);
        _ = builder.Property(e => e.IsActive);
        _ = builder.Property(e => e.TranslationsJson);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.TenantId, e.Code }).IsUnique();
        _ = builder.HasIndex(e => e.ParentId);
    }
}
