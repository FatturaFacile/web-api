// <copyright file="CustomerSpecialPriceConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Pricing;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="CustomerSpecialPrice"/> to "customer_special_prices". The product has no foreign key: the products
/// table is not part of this API.
/// </summary>
public sealed class CustomerSpecialPriceConfiguration : IEntityTypeConfiguration<CustomerSpecialPrice>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<CustomerSpecialPrice> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("customer_special_prices");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(p => p.TenantId);
        _ = builder.Property(p => p.CustomerId).IsRequired();
        _ = builder.Property(p => p.ProductId).IsRequired();
        _ = builder.Property(p => p.FixedPrice).HasPrecision(18, 4);
        _ = builder.Property(p => p.DiscountCascade).HasMaxLength(DiscountModes.CascadeMaxLength);
        _ = builder.Property(p => p.DiscountMode).HasMaxLength(20).IsRequired();
        _ = builder.Property(p => p.Currency).HasMaxLength(3).IsRequired();
        _ = builder.Property(p => p.ValidFrom);
        _ = builder.Property(p => p.ValidTo);

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(p => p.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<Contact>().WithMany().HasForeignKey(p => p.CustomerId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(p => new { p.TenantId, p.CustomerId, p.ProductId });
    }
}
