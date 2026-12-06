// <copyright file="PriceListItemConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="PriceListItem"/> to "price_list_items". The product has no foreign key yet: the products table is
/// not part of this API.
/// </summary>
public sealed class PriceListItemConfiguration : IEntityTypeConfiguration<PriceListItem>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<PriceListItem> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("price_list_items");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(i => i.PriceListId).IsRequired();
        _ = builder.Property(i => i.TenantId);
        _ = builder.Property(i => i.ProductId).IsRequired();
        _ = builder.Property(i => i.Price).HasPrecision(18, 4);
        _ = builder.Property(i => i.MinQuantity).HasPrecision(18, 4);
        _ = builder.Property(i => i.MaxQuantity).HasPrecision(18, 4);
        _ = builder.Property(i => i.DiscountCascade).HasMaxLength(DiscountModes.CascadeMaxLength);
        _ = builder.Property(i => i.DiscountMode).HasMaxLength(20).IsRequired();
        _ = builder.Property(i => i.ValidFrom);
        _ = builder.Property(i => i.ValidTo);

        _ = builder.HasOne<PriceList>().WithMany().HasForeignKey(i => i.PriceListId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(i => new { i.PriceListId, i.ProductId });
    }
}
