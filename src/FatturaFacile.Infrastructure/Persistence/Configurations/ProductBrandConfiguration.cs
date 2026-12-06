// <copyright file="ProductBrandConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="ProductBrand"/> to "product_brands".
/// </summary>
public sealed class ProductBrandConfiguration : IEntityTypeConfiguration<ProductBrand>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<ProductBrand> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("product_brands");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(b => b.TenantId);
        _ = builder.Property(b => b.Name).HasMaxLength(ProductBrand.NameMaxLength).IsRequired();

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(b => b.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(b => new { b.TenantId, b.Name }).IsUnique().HasFilter("deleted_at IS NULL");
    }
}
