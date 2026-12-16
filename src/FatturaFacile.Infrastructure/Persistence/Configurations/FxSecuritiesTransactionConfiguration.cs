// <copyright file="FxSecuritiesTransactionConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.FxHedging;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="FxSecuritiesTransaction"/> to the Laravel table "fxh_securities_transactions".</summary>
public sealed class FxSecuritiesTransactionConfiguration : IEntityTypeConfiguration<FxSecuritiesTransaction>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<FxSecuritiesTransaction> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("fxh_securities_transactions");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.HoldingId);
        _ = builder.Property(e => e.TransactionType).HasMaxLength(24).IsRequired();
        _ = builder.Property(e => e.TradeDate);
        _ = builder.Property(e => e.Quantity).HasPrecision(18, 4);
        _ = builder.Property(e => e.Price).HasPrecision(18, 6);
        _ = builder.Property(e => e.GrossAmount).HasPrecision(18, 2);
        _ = builder.Property(e => e.Fees).HasPrecision(18, 2);
        _ = builder.Property(e => e.AccruedInterest).HasPrecision(18, 2);
        _ = builder.Property(e => e.WithholdingTax).HasPrecision(18, 2);
        _ = builder.Property(e => e.NetAmount).HasPrecision(18, 2);
        _ = builder.Property(e => e.RealizedPnl).HasPrecision(18, 2);
        _ = builder.Property(e => e.Notes).HasMaxLength(255);
        _ = builder.HasOne<FxSecuritiesHolding>().WithMany().HasForeignKey(e => e.HoldingId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.TenantId, e.HoldingId, e.TradeDate });
    }
}
