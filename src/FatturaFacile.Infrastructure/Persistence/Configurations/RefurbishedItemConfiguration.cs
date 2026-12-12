// <copyright file="RefurbishedItemConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Returns;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="RefurbishedItem"/> to the table "returns_refurbished_items".
/// </summary>
public sealed class RefurbishedItemConfiguration : IEntityTypeConfiguration<RefurbishedItem>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<RefurbishedItem> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("returns_refurbished_items");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(i => i.TenantId);
        _ = builder.Property(i => i.RefurbishedSku).HasMaxLength(RefurbishedItem.SkuMaxLength).IsRequired();
        _ = builder.Property(i => i.OriginalProductId);
        _ = builder.Property(i => i.RefurbishedProductId);
        _ = builder.Property(i => i.ReturnGradingInspectionId);
        _ = builder.Property(i => i.CustomerReturnId);
        _ = builder.Property(i => i.RmaId);
        _ = builder.Property(i => i.Grade).HasMaxLength(RefurbishedItem.GradeMaxLength).IsRequired();
        _ = builder.Property(i => i.SerialNumber).HasMaxLength(RefurbishedItem.IdentifierMaxLength);
        _ = builder.Property(i => i.LotNumber).HasMaxLength(RefurbishedItem.IdentifierMaxLength);
        _ = builder.Property(i => i.Quantity).HasPrecision(18, 4);
        _ = builder.Property(i => i.OriginalCost).HasPrecision(18, 4);
        _ = builder.Property(i => i.DevaluationPercent).HasPrecision(7, 2);
        _ = builder.Property(i => i.RefurbishmentCost).HasPrecision(18, 4);
        _ = builder.Property(i => i.NewUnitCost).HasPrecision(18, 4);
        _ = builder.Property(i => i.SuggestedSalePrice).HasPrecision(18, 4);
        _ = builder.Property(i => i.WarehouseId);
        _ = builder.Property(i => i.WorkOrderStatus).HasMaxLength(30).IsRequired();
        _ = builder.Property(i => i.WorkOrderStepsJson);
        _ = builder.Property(i => i.StockMovementId);
        _ = builder.Property(i => i.IsAvailable);
        _ = builder.Property(i => i.Notes).HasMaxLength(RefurbishedItem.NotesMaxLength);

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(i => i.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(i => new { i.TenantId, i.RefurbishedSku }).IsUnique();
        _ = builder.HasIndex(i => new { i.TenantId, i.Grade });
        _ = builder.HasIndex(i => new { i.TenantId, i.OriginalProductId });
    }
}
