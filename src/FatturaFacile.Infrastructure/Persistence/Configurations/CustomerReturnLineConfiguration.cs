// <copyright file="CustomerReturnLineConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Returns;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="CustomerReturnLine"/> to "returns_customer_return_lines". The lines of the source documents and the product
/// have no foreign keys, as the other cross-module references of the migration.
/// </summary>
public sealed class CustomerReturnLineConfiguration : IEntityTypeConfiguration<CustomerReturnLine>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<CustomerReturnLine> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("returns_customer_return_lines");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(l => l.TenantId);
        _ = builder.Property(l => l.CustomerReturnId);
        _ = builder.Property(l => l.InvoiceItemId);
        _ = builder.Property(l => l.DeliveryNoteItemId);
        _ = builder.Property(l => l.SalesOrderItemId);
        _ = builder.Property(l => l.ProductId);
        _ = builder.Property(l => l.Description).HasMaxLength(CustomerReturnLine.DescriptionMaxLength).IsRequired();
        _ = builder.Property(l => l.Quantity).HasPrecision(18, 4);
        _ = builder.Property(l => l.QuantityReceived).HasPrecision(18, 4);
        _ = builder.Property(l => l.QuantityInspected).HasPrecision(18, 4);
        _ = builder.Property(l => l.UnitPrice).HasPrecision(18, 4);
        _ = builder.Property(l => l.TaxRate).HasPrecision(7, 2);
        _ = builder.Property(l => l.SerialNumber).HasMaxLength(CustomerReturnLine.IdentifierMaxLength);
        _ = builder.Property(l => l.LotNumber).HasMaxLength(CustomerReturnLine.IdentifierMaxLength);
        _ = builder.Property(l => l.ReasonCode).HasMaxLength(ReturnReasonCode.CodeMaxLength);
        _ = builder.Property(l => l.Grade).HasMaxLength(32);
        _ = builder.Property(l => l.Disposition).HasMaxLength(32);
        _ = builder.Property(l => l.PhotoUrlsJson);
        _ = builder.Property(l => l.InspectionNotes).HasMaxLength(CustomerReturn.NotesMaxLength);
        _ = builder.Property(l => l.StockMovementId);
        _ = builder.Ignore(l => l.PhotoUrls);

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(l => l.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<CustomerReturn>().WithMany().HasForeignKey(l => l.CustomerReturnId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(l => new { l.TenantId, l.CustomerReturnId });
        _ = builder.HasIndex(l => new { l.TenantId, l.ProductId });
    }
}
