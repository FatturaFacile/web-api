// <copyright file="RetailSalePromotionConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.FiscalRetail;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>The mapping of <see cref="RetailSalePromotion"/>.</summary>
public sealed class RetailSalePromotionConfiguration : IEntityTypeConfiguration<RetailSalePromotion>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<RetailSalePromotion> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("retail_sale_promotions");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.PosSaleId);
        _ = builder.Property(e => e.PromotionId);
        _ = builder.Property(e => e.Code).HasMaxLength(40).IsRequired();
        _ = builder.Property(e => e.Name).HasMaxLength(190).IsRequired();
        _ = builder.Property(e => e.DiscountNet).HasPrecision(15, 2);
        _ = builder.HasIndex(e => new { e.TenantId, e.PosSaleId });
    }
}
