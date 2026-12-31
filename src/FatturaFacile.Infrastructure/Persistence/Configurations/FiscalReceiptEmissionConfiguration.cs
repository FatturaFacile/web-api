// <copyright file="FiscalReceiptEmissionConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.FiscalPrinters;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>The mapping of <see cref="FiscalReceiptEmission"/>.</summary>
public sealed class FiscalReceiptEmissionConfiguration : IEntityTypeConfiguration<FiscalReceiptEmission>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<FiscalReceiptEmission> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("fiscal_receipt_emissions");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(e => e.DocumentType).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.TransmissionStatus).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.LotteryCode).HasMaxLength(8);
        _ = builder.Property(e => e.CustomerTaxIdForInvoice).HasMaxLength(20);
        _ = builder.Property(e => e.OriginalMatricolaRt).HasMaxLength(20);
        _ = builder.Property(e => e.VoidReason).HasMaxLength(255);
        _ = builder.Property(e => e.IdempotencyKey).HasMaxLength(100);
        _ = builder.Property(e => e.CashAmount).HasPrecision(15, 2);
        _ = builder.Property(e => e.ElectronicAmount).HasPrecision(15, 2);
        _ = builder.Property(e => e.CashRoundingDelta).HasPrecision(15, 2);
        _ = builder.Property(e => e.TotalAmount).HasPrecision(15, 2);
        _ = builder.Property(e => e.PosOrderId);
        _ = builder.Property(e => e.FiscalDeviceId);
        _ = builder.Property(e => e.ZClosureNumber);
        _ = builder.Property(e => e.ReceiptProgressiveNumber);
        _ = builder.Property(e => e.OriginalEmissionId);
        _ = builder.Property(e => e.OriginalEmissionDate);
        _ = builder.Property(e => e.OriginalZClosureNumber);
        _ = builder.Property(e => e.OriginalReceiptNumber);
        _ = builder.Property(e => e.VatBreakdownJson);
        _ = builder.Property(e => e.LinesJson);
        _ = builder.Property(e => e.IssuedByUserId);
        _ = builder.Property(e => e.RawRequestPayload);
        _ = builder.Property(e => e.RawDeviceResponse);
        _ = builder.Property(e => e.EmittedAt);
        _ = builder.Property(e => e.LockVersion).IsConcurrencyToken();
        _ = builder.HasIndex(e => new { e.TenantId, e.FiscalDeviceId, e.EmittedAt });
        _ = builder.HasIndex(e => new { e.TenantId, e.OriginalEmissionId });

        // A retry under the same key, or a second sale of the same order, can never create a second printable document.
        _ = builder.HasIndex(e => new { e.TenantId, e.IdempotencyKey }).IsUnique()
            .HasFilter("idempotency_key IS NOT NULL AND transmission_status <> 'Failed' AND deleted_at IS NULL");
        _ = builder.HasIndex(e => new { e.TenantId, e.PosOrderId }).IsUnique()
            .HasFilter("pos_order_id IS NOT NULL AND document_type = 'SaleReceipt' AND transmission_status <> 'Failed' AND deleted_at IS NULL");
    }
}
