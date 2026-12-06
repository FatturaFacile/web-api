// <copyright file="SbcVanSellingRouteConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Sales.BoundedContext;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="SbcVanSellingRoute"/> to "sbc_van_selling_routes". The tenant cascades on delete.
/// </summary>
public sealed class SbcVanSellingRouteConfiguration : IEntityTypeConfiguration<SbcVanSellingRoute>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<SbcVanSellingRoute> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("sbc_van_selling_routes");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId).HasColumnName("tenant_id");
        _ = builder.Property(e => e.RouteCode).HasColumnName("route_code").HasMaxLength(255).IsRequired();
        _ = builder.Property(e => e.DriverAgentName).HasColumnName("driver_agent_name").HasMaxLength(255).IsRequired();
        _ = builder.Property(e => e.VehiclePlate).HasColumnName("vehicle_plate").HasMaxLength(255).IsRequired();
        _ = builder.Property(e => e.TravelingWarehouseCode).HasColumnName("traveling_warehouse_code").HasMaxLength(255).IsRequired();
        _ = builder.Property(e => e.DocumentSeriesSezionale).HasColumnName("document_series_sezionale").HasMaxLength(255).IsRequired();
        _ = builder.Property(e => e.LoadedStockQty).HasColumnName("loaded_stock_qty").HasPrecision(18, 3);
        _ = builder.Property(e => e.SoldStockQty).HasColumnName("sold_stock_qty").HasPrecision(18, 3);
        _ = builder.Property(e => e.ReturnedUnsoldQty).HasColumnName("returned_unsold_qty").HasPrecision(18, 3);
        _ = builder.Property(e => e.StockVarianceQty).HasColumnName("stock_variance_qty").HasPrecision(18, 3);
        _ = builder.Property(e => e.ExpectedCashAmount).HasColumnName("expected_cash_amount").HasPrecision(18, 2);
        _ = builder.Property(e => e.CollectedCashAmount).HasColumnName("collected_cash_amount").HasPrecision(18, 2);
        _ = builder.Property(e => e.ElectronicPaymentAmount).HasColumnName("electronic_payment_amount").HasPrecision(18, 2);
        _ = builder.Property(e => e.CashDiscrepancyAmount).HasColumnName("cash_discrepancy_amount").HasPrecision(18, 2);
        _ = builder.Property(e => e.Currency).HasColumnName("currency").HasMaxLength(255).IsRequired();
        _ = builder.Property(e => e.BluetoothEscposPayload).HasColumnName("bluetooth_escpos_payload");
        _ = builder.Property(e => e.OfflineSyncBatchId).HasColumnName("offline_sync_batch_id").HasMaxLength(255);
        _ = builder.Property(e => e.ReconciliationStatus).HasColumnName("reconciliation_status").HasMaxLength(255).IsRequired();
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => e.TenantId);
    }
}
