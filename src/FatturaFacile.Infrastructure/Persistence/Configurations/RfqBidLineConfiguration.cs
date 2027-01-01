// <copyright file="RfqBidLineConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Buying.Rfqs;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="RfqBidLine"/> to "procurement_supplier_quote_lines".
/// </summary>
public sealed class RfqBidLineConfiguration : IEntityTypeConfiguration<RfqBidLine>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<RfqBidLine> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("procurement_supplier_quote_lines");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(l => l.TenantId);
        _ = builder.Property(l => l.IsNoBid);
        _ = builder.Property(l => l.Quantity).HasPrecision(12, 4);
        _ = builder.Property(l => l.UnitPrice).HasPrecision(18, 4);
        _ = builder.Property(l => l.DiscountPercent).HasPrecision(5, 2);
        _ = builder.Property(l => l.NetUnitPrice).HasPrecision(18, 4);
        _ = builder.Property(l => l.TaxRate).HasPrecision(5, 2);
        _ = builder.Property(l => l.LineTotal).HasPrecision(15, 2);
        _ = builder.Property(l => l.LineTotalNet).HasPrecision(18, 4);
        _ = builder.Property(l => l.MinimumOrderQuantity).HasPrecision(18, 4);
        _ = builder.Property(l => l.LineWeightedScore).HasPrecision(5, 2);
        _ = builder.Property(l => l.SupplierNotes);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(l => l.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<RfqBid>().WithMany().HasForeignKey(l => l.SupplierQuoteId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<RfqLine>().WithMany().HasForeignKey(l => l.RfqLineId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(l => l.SupplierQuoteId);
    }
}
