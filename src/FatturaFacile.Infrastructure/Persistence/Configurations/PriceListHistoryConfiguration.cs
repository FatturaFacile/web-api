// <copyright file="PriceListHistoryConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Pricing;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="PriceListHistory"/> to "price_list_histories". The references to the price list, the item, the special
/// price and the product carry no foreign key, so that the history survives the deletion of what it describes.
/// </summary>
public sealed class PriceListHistoryConfiguration : IEntityTypeConfiguration<PriceListHistory>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<PriceListHistory> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("price_list_histories");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(h => h.TenantId);
        _ = builder.Property(h => h.PriceListId);
        _ = builder.Property(h => h.PriceListItemId);
        _ = builder.Property(h => h.CustomerSpecialPriceId);
        _ = builder.Property(h => h.ProductId);
        _ = builder.Property(h => h.OldPrice).HasPrecision(18, 4);
        _ = builder.Property(h => h.NewPrice).HasPrecision(18, 4);
        _ = builder.Property(h => h.OldDiscountCascade).HasMaxLength(120);
        _ = builder.Property(h => h.NewDiscountCascade).HasMaxLength(120);
        _ = builder.Property(h => h.EffectiveAt);
        _ = builder.Property(h => h.ChangedByUserId);
        _ = builder.Property(h => h.Reason).HasMaxLength(PriceListHistory.ReasonMaxLength);

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(h => h.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(h => new { h.TenantId, h.PriceListId });
        _ = builder.HasIndex(h => h.PriceListItemId);
    }
}
