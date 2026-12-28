// <copyright file="FiscalPrinterDeviceConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.FiscalPrinters;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>The mapping of <see cref="FiscalPrinterDevice"/>.</summary>
public sealed class FiscalPrinterDeviceConfiguration : IEntityTypeConfiguration<FiscalPrinterDevice>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<FiscalPrinterDevice> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("fiscal_printer_devices");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(e => e.Name).HasMaxLength(120).IsRequired();
        _ = builder.Property(e => e.CountryCode).HasMaxLength(2).IsRequired();
        _ = builder.Property(e => e.DriverProtocol).HasMaxLength(40).IsRequired();
        _ = builder.Property(e => e.MatricolaRt).HasMaxLength(20);
        _ = builder.Property(e => e.IpAddressOrSerialPort).HasMaxLength(120);
        _ = builder.Property(e => e.UidMwst).HasMaxLength(30);
        _ = builder.Property(e => e.Status).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.StoreWarehouseId);
        _ = builder.Property(e => e.PosTerminalId);
        _ = builder.Property(e => e.Port);
        _ = builder.Property(e => e.TimeoutMs);
        _ = builder.Property(e => e.VatDepartmentMappingJson);
        _ = builder.Property(e => e.PaymentTerminalConfigJson);
        _ = builder.Property(e => e.DriverConfigProtected);
        _ = builder.Property(e => e.LastPingAt);
        _ = builder.Property(e => e.LastZClosureAt);
        _ = builder.Property(e => e.LastIssuedAt);
        _ = builder.Property(e => e.LockVersion).IsConcurrencyToken();
        _ = builder.HasIndex(e => new { e.TenantId, e.CountryCode, e.Status });
    }
}
