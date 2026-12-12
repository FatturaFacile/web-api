// <copyright file="StockTerminalScanConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="StockTerminalScan"/> to "stock_terminal_scans".
/// </summary>
public sealed class StockTerminalScanConfiguration : IEntityTypeConfiguration<StockTerminalScan>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<StockTerminalScan> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("stock_terminal_scans");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(s => s.TenantId);
        _ = builder.Property(s => s.DeviceId).HasMaxLength(StockTerminalScan.IdMaxLength).IsRequired();
        _ = builder.Property(s => s.ClientScanId).HasMaxLength(StockTerminalScan.IdMaxLength).IsRequired();
        _ = builder.Property(s => s.Operation).HasMaxLength(20).IsRequired();
        _ = builder.Property(s => s.UserId);
        _ = builder.Property(s => s.PayloadJson).IsRequired();
        _ = builder.Property(s => s.ResultJson);

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(s => s.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(s => new { s.TenantId, s.DeviceId, s.ClientScanId }).IsUnique();
    }
}
