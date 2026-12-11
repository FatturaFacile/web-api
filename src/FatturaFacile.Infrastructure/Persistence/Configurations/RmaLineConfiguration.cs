// <copyright file="RmaLineConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Returns;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="RmaLine"/> to the table "returns_rma_lines".
/// </summary>
public sealed class RmaLineConfiguration : IEntityTypeConfiguration<RmaLine>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<RmaLine> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("returns_rma_lines");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(l => l.TenantId);
        _ = builder.Property(l => l.RmaId);
        _ = builder.Property(l => l.InvoiceItemId);
        _ = builder.Property(l => l.SalesOrderItemId);
        _ = builder.Property(l => l.ProductId);
        _ = builder.Property(l => l.Description).HasMaxLength(RmaLine.DescriptionMaxLength).IsRequired();
        _ = builder.Property(l => l.Quantity).HasPrecision(18, 4);
        _ = builder.Property(l => l.QuantityReceived).HasPrecision(18, 4);
        _ = builder.Property(l => l.QuantityInspected).HasPrecision(18, 4);
        _ = builder.Property(l => l.UnitPrice).HasPrecision(18, 4);
        _ = builder.Property(l => l.SerialNumber).HasMaxLength(RmaLine.IdentifierMaxLength);
        _ = builder.Property(l => l.LotNumber).HasMaxLength(RmaLine.IdentifierMaxLength);
        _ = builder.Property(l => l.ReasonCode).HasMaxLength(ReturnReasonCode.CodeMaxLength);
        _ = builder.Property(l => l.Disposition).HasMaxLength(32);
        _ = builder.Property(l => l.DispositionWarehouseId);
        _ = builder.Property(l => l.SupplierId);
        _ = builder.Property(l => l.InspectionNotes).HasMaxLength(RmaLine.NotesMaxLength);
        _ = builder.Property(l => l.StockMovementId);

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(l => l.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<Rma>().WithMany().HasForeignKey(l => l.RmaId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(l => new { l.TenantId, l.RmaId });
        _ = builder.HasIndex(l => new { l.TenantId, l.InvoiceItemId });
        _ = builder.HasIndex(l => new { l.TenantId, l.SalesOrderItemId });
        _ = builder.HasIndex(l => new { l.TenantId, l.ProductId });
    }
}
