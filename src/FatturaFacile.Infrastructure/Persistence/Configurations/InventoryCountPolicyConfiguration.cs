// <copyright file="InventoryCountPolicyConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="InventoryCountPolicy"/> to "inventory_count_policies".
/// </summary>
public sealed class InventoryCountPolicyConfiguration : IEntityTypeConfiguration<InventoryCountPolicy>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<InventoryCountPolicy> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("inventory_count_policies");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(p => p.TenantId);
        _ = builder.Property(p => p.AbcAShare).HasPrecision(5, 2);
        _ = builder.Property(p => p.AbcBShare).HasPrecision(5, 2);
        _ = builder.Property(p => p.AbcPeriodDays);
        _ = builder.Property(p => p.NewItemClass).HasMaxLength(1).IsRequired();

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(p => p.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(p => p.TenantId);
    }
}
