// <copyright file="StockReservationLineConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="StockReservationLine"/> to "stock_reservation_lines".
/// </summary>
public sealed class StockReservationLineConfiguration : IEntityTypeConfiguration<StockReservationLine>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<StockReservationLine> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("stock_reservation_lines");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(l => l.TenantId);
        _ = builder.Property(l => l.StockReservationId).IsRequired();
        _ = builder.Property(l => l.StockQuantId).IsRequired();
        _ = builder.Property(l => l.Quantity).HasPrecision(18, 4);

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(l => l.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<StockReservation>().WithMany().HasForeignKey(l => l.StockReservationId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<StockQuant>().WithMany().HasForeignKey(l => l.StockQuantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(l => l.StockReservationId);
    }
}
