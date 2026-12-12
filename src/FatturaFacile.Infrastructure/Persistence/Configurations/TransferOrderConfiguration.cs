// <copyright file="TransferOrderConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="TransferOrder"/> to "transfer_orders".
/// </summary>
public sealed class TransferOrderConfiguration : IEntityTypeConfiguration<TransferOrder>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<TransferOrder> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("transfer_orders");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(o => o.TenantId);
        _ = builder.Property(o => o.CompanyId);
        _ = builder.Property(o => o.TransferNumber).HasMaxLength(50).IsRequired();
        _ = builder.Property(o => o.SourceWarehouseId).IsRequired();
        _ = builder.Property(o => o.DestinationWarehouseId).IsRequired();
        _ = builder.Property(o => o.TransitBinId);
        _ = builder.Property(o => o.Status).HasMaxLength(30).IsRequired();
        _ = builder.Property(o => o.Purpose).HasMaxLength(30).IsRequired();
        _ = builder.Property(o => o.IsInterCompany);
        _ = builder.Property(o => o.DeliveryNoteId);
        _ = builder.Property(o => o.InterCompanyInvoiceId);
        _ = builder.Property(o => o.RequestedDate);
        _ = builder.Property(o => o.Notes).HasMaxLength(TransferOrder.NotesMaxLength);
        _ = builder.Property(o => o.ApprovedBy);
        _ = builder.Property(o => o.ApprovedAt);
        _ = builder.Property(o => o.ShippedBy);
        _ = builder.Property(o => o.ShippedAt);
        _ = builder.Property(o => o.ReceivedBy);
        _ = builder.Property(o => o.ReceivedAt);
        _ = builder.Property(o => o.ClosedAt);

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(o => o.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<Warehouse>().WithMany().HasForeignKey(o => o.SourceWarehouseId).OnDelete(DeleteBehavior.Restrict);
        _ = builder.HasOne<Warehouse>().WithMany().HasForeignKey(o => o.DestinationWarehouseId).OnDelete(DeleteBehavior.Restrict);
        _ = builder.HasOne<WarehouseBin>().WithMany().HasForeignKey(o => o.TransitBinId).OnDelete(DeleteBehavior.Restrict);
        _ = builder.HasIndex(o => new { o.TenantId, o.TransferNumber }).IsUnique();
        _ = builder.HasIndex(o => o.Status);
        _ = builder.HasIndex(o => o.SourceWarehouseId);
        _ = builder.HasIndex(o => o.DestinationWarehouseId);
    }
}
