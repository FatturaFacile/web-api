// <copyright file="QuoteItemConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Sales;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="QuoteItem"/> to "quote_items". The product and the tax code have no foreign key: the products and
/// taxes tables are not part of this API yet.
/// </summary>
public sealed class QuoteItemConfiguration : IEntityTypeConfiguration<QuoteItem>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<QuoteItem> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("quote_items");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(i => i.TenantId);
        _ = builder.Property(i => i.QuoteId).IsRequired();
        _ = builder.Property(i => i.Position);
        _ = builder.Property(i => i.ProductId);
        _ = builder.Property(i => i.Description).HasMaxLength(QuoteItem.DescriptionMaxLength).IsRequired();
        _ = builder.Property(i => i.Quantity).HasPrecision(18, 4);
        _ = builder.Property(i => i.UnitPrice).HasPrecision(18, 4);
        _ = builder.Property(i => i.TaxRate).HasPrecision(7, 2);
        _ = builder.Property(i => i.DiscountPercentage).HasPrecision(7, 2);
        _ = builder.Property(i => i.LineTotal).HasPrecision(18, 2);
        _ = builder.Property(i => i.TaxCodeId);
        _ = builder.Property(i => i.CostPrice).HasPrecision(18, 4);
        _ = builder.Property(i => i.MarginPercentage).HasPrecision(9, 2);
        _ = builder.Property(i => i.Uom).HasMaxLength(QuoteItem.UomMaxLength).IsRequired();
        _ = builder.Property(i => i.Notes);
        _ = builder.Property(i => i.ConfigurationSnapshot);
        _ = builder.Property(i => i.LaborCost).HasPrecision(18, 4);
        _ = builder.Property(i => i.IsOptional);
        _ = builder.Property(i => i.IsSelected);
        _ = builder.Ignore(i => i.IsBillable);

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(i => i.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<Quote>().WithMany().HasForeignKey(i => i.QuoteId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(i => i.QuoteId);
        _ = builder.HasIndex(i => i.ProductId);
    }
}
