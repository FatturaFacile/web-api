// <copyright file="GeographicPriceListItemOverrideConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.MultiBranch;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="GeographicPriceListItemOverride"/> to "geographic_price_list_item_overrides".</summary>
public sealed class GeographicPriceListItemOverrideConfiguration : IEntityTypeConfiguration<GeographicPriceListItemOverride>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<GeographicPriceListItemOverride> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("geographic_price_list_item_overrides");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(o => o.TenantId);
        _ = builder.Property(o => o.GeoPriceListId);
        _ = builder.Property(o => o.ProductId);
        _ = builder.Property(o => o.OverrideUnitPrice).HasPrecision(14, 4);
        _ = builder.Property(o => o.MinQuantity).HasPrecision(14, 4);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(o => o.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<GeographicRegionalPriceList>().WithMany().HasForeignKey(o => o.GeoPriceListId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(o => new { o.GeoPriceListId, o.ProductId, o.MinQuantity }).IsUnique().HasFilter("deleted_at IS NULL");
        _ = builder.HasIndex(o => new { o.TenantId, o.ProductId });
    }
}
