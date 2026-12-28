// <copyright file="PosTerminalConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.PointOfSale;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>The mapping of <see cref="PosTerminal"/>.</summary>
public sealed class PosTerminalConfiguration : IEntityTypeConfiguration<PosTerminal>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<PosTerminal> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("pos_terminals");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(e => e.TerminalCode).HasMaxLength(40).IsRequired();
        _ = builder.Property(e => e.Name).HasMaxLength(160).IsRequired();
        _ = builder.Property(e => e.WarehouseId);
        _ = builder.Property(e => e.LegalEntityId);
        _ = builder.Property(e => e.PriceListId);
        _ = builder.Property(e => e.FiscalDeviceId);
        _ = builder.Property(e => e.OfflineEnabled);
        _ = builder.Property(e => e.Jurisdiction).HasMaxLength(2).IsRequired();
        _ = builder.Property(e => e.SettingsJson);
        _ = builder.Property(e => e.IsActive);
        _ = builder.Property(e => e.Channel).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.BranchName).HasMaxLength(120);
        _ = builder.Property(e => e.HardwareSerial).HasMaxLength(100);
        _ = builder.Property(e => e.RtSerialNumber).HasMaxLength(50);
        _ = builder.Property(e => e.FiscalPrinterModel).HasMaxLength(80);
        _ = builder.Property(e => e.PaymentTerminalProvider).HasMaxLength(60);
        _ = builder.Property(e => e.PaymentMethods).HasMaxLength(200);
        _ = builder.Property(e => e.ReceiptPrefix).HasMaxLength(10);
        _ = builder.Property(e => e.LastOrderNumber);
        _ = builder.Property(e => e.LastReportNumber);
        _ = builder.HasIndex(e => new { e.TenantId, e.TerminalCode }).IsUnique().HasFilter("deleted_at IS NULL");
    }
}
