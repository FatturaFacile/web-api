// <copyright file="SbcFranchisingAffiliateConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Sales.BoundedContext;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="SbcFranchisingAffiliate"/> to "sbc_franchising_affiliates". The tenant cascades on delete.
/// </summary>
public sealed class SbcFranchisingAffiliateConfiguration : IEntityTypeConfiguration<SbcFranchisingAffiliate>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<SbcFranchisingAffiliate> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("sbc_franchising_affiliates");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId).HasColumnName("tenant_id");
        _ = builder.Property(e => e.DossierId).HasColumnName("dossier_id");
        _ = builder.Property(e => e.AffiliateCode).HasColumnName("affiliate_code").HasMaxLength(255).IsRequired();
        _ = builder.Property(e => e.FranchisorBrand).HasColumnName("franchisor_brand").HasMaxLength(255).IsRequired();
        _ = builder.Property(e => e.StoreName).HasColumnName("store_name").HasMaxLength(255).IsRequired();
        _ = builder.Property(e => e.Country).HasColumnName("country").HasMaxLength(255).IsRequired();
        _ = builder.Property(e => e.Currency).HasColumnName("currency").HasMaxLength(255).IsRequired();
        _ = builder.Property(e => e.SellOutTurnover).HasColumnName("sell_out_turnover").HasPrecision(18, 2);
        _ = builder.Property(e => e.RoyaltyRatePct).HasColumnName("royalty_rate_pct").HasPrecision(18, 2);
        _ = builder.Property(e => e.MarketingFundRatePct).HasColumnName("marketing_fund_rate_pct").HasPrecision(18, 2);
        _ = builder.Property(e => e.CalculatedRoyaltyAmount).HasColumnName("calculated_royalty_amount").HasPrecision(18, 2);
        _ = builder.Property(e => e.CalculatedMarketingFundAmount).HasColumnName("calculated_marketing_fund_amount").HasPrecision(18, 2);
        _ = builder.Property(e => e.TotalFeeInvoiceable).HasColumnName("total_fee_invoiceable").HasPrecision(18, 2);
        _ = builder.Property(e => e.PushedPriceListVersion).HasColumnName("pushed_price_list_version").HasMaxLength(255).IsRequired();
        _ = builder.Property(e => e.NetworkAvgTurnover).HasColumnName("network_avg_turnover").HasPrecision(18, 2);
        _ = builder.Property(e => e.BenchmarkIndexPct).HasColumnName("benchmark_index_pct").HasPrecision(18, 2);
        _ = builder.Property(e => e.Status).HasColumnName("status").HasMaxLength(255).IsRequired();
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => e.TenantId);
    }
}
