// <copyright file="PosOrderConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.PointOfSale;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>The mapping of <see cref="PosOrder"/>.</summary>
public sealed class PosOrderConfiguration : IEntityTypeConfiguration<PosOrder>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<PosOrder> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("pos_orders");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(e => e.PosSessionId);
        _ = builder.Property(e => e.PosTerminalId);
        _ = builder.Property(e => e.SequenceNumber);
        _ = builder.Property(e => e.OrderNumber).HasMaxLength(60);
        _ = builder.Property(e => e.ClientOfflineUuid);
        _ = builder.Property(e => e.CustomerId);
        _ = builder.Property(e => e.PriceListId);
        _ = builder.Property(e => e.SubtotalNet).HasPrecision(15, 2);
        _ = builder.Property(e => e.TotalVat).HasPrecision(15, 2);
        _ = builder.Property(e => e.TotalGross).HasPrecision(15, 2);
        _ = builder.Property(e => e.CashRoundingAdjustment).HasPrecision(8, 2);
        _ = builder.Property(e => e.ChangeGiven).HasPrecision(15, 2);
        _ = builder.Property(e => e.Status).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.DocumentType).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.LinkedInvoiceId);
        _ = builder.Property(e => e.CommercialDocumentId);
        _ = builder.Property(e => e.IssuedAt);
        _ = builder.Property(e => e.Note).HasMaxLength(500);
        _ = builder.Property(e => e.TableLabel).HasMaxLength(80);
        _ = builder.Property(e => e.SyncConflict);
        _ = builder.Property(e => e.ConflictDetails);
        _ = builder.Property(e => e.OfflineReceiptNumber).HasMaxLength(50);
        _ = builder.Property(e => e.SyncedAt);
        _ = builder.HasIndex(e => new { e.TenantId, e.ClientOfflineUuid }).IsUnique().HasFilter("deleted_at IS NULL");
        _ = builder.HasIndex(e => new { e.PosTerminalId, e.SequenceNumber }).IsUnique().HasFilter("sequence_number IS NOT NULL");
        _ = builder.HasIndex(e => new { e.PosSessionId, e.Status });
        _ = builder.HasIndex(e => new { e.TenantId, e.OrderNumber });
    }
}
