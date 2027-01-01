// <copyright file="ConsignmentLotPositionConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ConsignmentStock;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations.ConsignmentStock;

/// <summary>
/// Mapping of <see cref="ConsignmentLotPosition"/>.
/// </summary>
public sealed class ConsignmentLotPositionConfiguration : IEntityTypeConfiguration<ConsignmentLotPosition>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<ConsignmentLotPosition> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("consignment_stock_lot_positions");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.SourceDdtNumber).HasMaxLength(60);
        _ = builder.Property(e => e.BatchOrSerialNumber).HasMaxLength(80);
        _ = builder.Property(e => e.Currency).HasMaxLength(3).IsRequired();
        _ = builder.Property(e => e.Status).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.InitialQuantity).HasPrecision(16, 4);
        _ = builder.Property(e => e.ConsumedQuantity).HasPrecision(16, 4);
        _ = builder.Property(e => e.ReturnedQuantity).HasPrecision(16, 4);
        _ = builder.Property(e => e.RemainingQuantity).HasPrecision(16, 4);
        _ = builder.Property(e => e.UnitPrice).HasPrecision(18, 4);
        _ = builder.Property(e => e.TaxRate).HasPrecision(7, 4);
        _ = builder.Property(e => e.Revision).IsConcurrencyToken();
        _ = builder.HasOne<ConsignmentAgreement>().WithMany().HasForeignKey(e => e.AgreementId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.TenantId, e.AgreementId, e.ProductId, e.DeliveryDate });
        _ = builder.HasIndex(e => new { e.TenantId, e.Status, e.DeadlineDate });
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
    }
}
