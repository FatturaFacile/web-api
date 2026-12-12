// <copyright file="StockItemCategoryConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="StockItemCategory"/> to "stock_item_categories".
/// </summary>
public sealed class StockItemCategoryConfiguration : IEntityTypeConfiguration<StockItemCategory>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<StockItemCategory> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("stock_item_categories");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(c => c.TenantId);
        _ = builder.Property(c => c.CompanyId);
        _ = builder.Property(c => c.ParentCategoryId);
        _ = builder.Property(c => c.Code).HasMaxLength(StockItemCategory.CodeMaxLength).IsRequired();
        _ = builder.Property(c => c.Name).HasMaxLength(StockItemCategory.NameMaxLength).IsRequired();
        _ = builder.Property(c => c.ValuationMethod).HasMaxLength(50).IsRequired();
        _ = builder.Property(c => c.InventoryAccountId);
        _ = builder.Property(c => c.CogsAccountId);
        _ = builder.Property(c => c.PpvAccountId);
        _ = builder.Property(c => c.LandedCostClearingAccountId);

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(c => c.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<StockItemCategory>().WithMany().HasForeignKey(c => c.ParentCategoryId).OnDelete(DeleteBehavior.SetNull);
        _ = builder.HasIndex(c => c.CompanyId);
        _ = builder.HasIndex(c => new { c.TenantId, c.Code });
    }
}
