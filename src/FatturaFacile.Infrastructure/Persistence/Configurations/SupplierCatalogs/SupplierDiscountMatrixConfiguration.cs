// <copyright file="SupplierDiscountMatrixConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.SupplierCatalogs;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations.SupplierCatalogs;

/// <summary>
/// Mapping of <see cref="SupplierDiscountMatrix"/>.
/// </summary>
public sealed class SupplierDiscountMatrixConfiguration : IEntityTypeConfiguration<SupplierDiscountMatrix>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<SupplierDiscountMatrix> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("sc_discount_matrices");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.RuleType).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.Code).HasMaxLength(120).IsRequired();
        _ = builder.Property(e => e.Description).HasMaxLength(255);
        _ = builder.Property(e => e.Source).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.Discount1).HasPrecision(6, 3);
        _ = builder.Property(e => e.Discount2).HasPrecision(6, 3);
        _ = builder.Property(e => e.Discount3).HasPrecision(6, 3);
        _ = builder.Property(e => e.NetOverridePrice).HasPrecision(18, 4);
        _ = builder.HasIndex(e => new { e.TenantId, e.SupplierId, e.RuleType, e.Code });
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
    }
}
