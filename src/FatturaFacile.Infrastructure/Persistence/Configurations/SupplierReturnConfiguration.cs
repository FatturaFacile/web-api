// <copyright file="SupplierReturnConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Returns;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="SupplierReturn"/> to the table "returns_supplier_returns".
/// </summary>
public sealed class SupplierReturnConfiguration : IEntityTypeConfiguration<SupplierReturn>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<SupplierReturn> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("returns_supplier_returns");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(r => r.TenantId);
        _ = builder.Property(r => r.ReturnNumber).HasMaxLength(SupplierReturn.NumberMaxLength).IsRequired();
        _ = builder.Property(r => r.SupplierId);
        _ = builder.Property(r => r.WarehouseId);
        _ = builder.Property(r => r.RmaId);
        _ = builder.Property(r => r.Status).HasMaxLength(16).IsRequired();
        _ = builder.Property(r => r.ReasonCode).HasMaxLength(ReturnReasonCode.CodeMaxLength);
        _ = builder.Property(r => r.Carrier).HasMaxLength(SupplierReturn.TransportMaxLength);
        _ = builder.Property(r => r.TrackingNumber).HasMaxLength(SupplierReturn.TransportMaxLength);
        _ = builder.Property(r => r.Currency).HasMaxLength(SupplierReturn.CurrencyLength).IsRequired();
        _ = builder.Property(r => r.CreditExpected).HasPrecision(18, 2);
        _ = builder.Property(r => r.CreditReceived).HasPrecision(18, 2);
        _ = builder.Property(r => r.ShippedAt);
        _ = builder.Property(r => r.CreditedAt);
        _ = builder.Property(r => r.ClosedAt);
        _ = builder.Property(r => r.CancelledAt);
        _ = builder.Property(r => r.Notes).HasMaxLength(SupplierReturn.NotesMaxLength);

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(r => r.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(r => new { r.TenantId, r.ReturnNumber }).IsUnique();
        _ = builder.HasIndex(r => new { r.TenantId, r.Status });
        _ = builder.HasIndex(r => new { r.TenantId, r.SupplierId });
        _ = builder.HasIndex(r => new { r.TenantId, r.RmaId });
    }
}
