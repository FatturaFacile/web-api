// <copyright file="SupplierReturnLineConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Returns;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="SupplierReturnLine"/> to the table "returns_supplier_return_lines".
/// </summary>
public sealed class SupplierReturnLineConfiguration : IEntityTypeConfiguration<SupplierReturnLine>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<SupplierReturnLine> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("returns_supplier_return_lines");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(l => l.TenantId);
        _ = builder.Property(l => l.SupplierReturnId);
        _ = builder.Property(l => l.ProductId);
        _ = builder.Property(l => l.Description).HasMaxLength(SupplierReturnLine.DescriptionMaxLength).IsRequired();
        _ = builder.Property(l => l.Quantity).HasPrecision(18, 4);
        _ = builder.Property(l => l.UnitCost).HasPrecision(18, 4);
        _ = builder.Property(l => l.GoodsReceiptItemId);
        _ = builder.Property(l => l.RmaLineId);
        _ = builder.Property(l => l.SerialNumber).HasMaxLength(SupplierReturnLine.IdentifierMaxLength);
        _ = builder.Property(l => l.LotNumber).HasMaxLength(SupplierReturnLine.IdentifierMaxLength);
        _ = builder.Property(l => l.StockMovementId);

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(l => l.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<SupplierReturn>().WithMany().HasForeignKey(l => l.SupplierReturnId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(l => new { l.TenantId, l.SupplierReturnId });
        _ = builder.HasIndex(l => new { l.TenantId, l.GoodsReceiptItemId });
        _ = builder.HasIndex(l => new { l.TenantId, l.ProductId });
    }
}
