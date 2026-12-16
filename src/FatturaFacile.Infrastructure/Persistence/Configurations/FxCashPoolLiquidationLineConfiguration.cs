// <copyright file="FxCashPoolLiquidationLineConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.FxHedging;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="FxCashPoolLiquidationLine"/> to the Laravel table "fxh_cash_pool_liquidation_lines".</summary>
public sealed class FxCashPoolLiquidationLineConfiguration : IEntityTypeConfiguration<FxCashPoolLiquidationLine>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<FxCashPoolLiquidationLine> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("fxh_cash_pool_liquidation_lines");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.LiquidationId);
        _ = builder.Property(e => e.ParticipantId);
        _ = builder.Property(e => e.CreditorNumbers).HasPrecision(24, 4);
        _ = builder.Property(e => e.DebtorNumbers).HasPrecision(24, 4);
        _ = builder.Property(e => e.CreditRate).HasPrecision(10, 4);
        _ = builder.Property(e => e.DebitRate).HasPrecision(10, 4);
        _ = builder.Property(e => e.CreditInterest).HasPrecision(18, 2);
        _ = builder.Property(e => e.DebitInterest).HasPrecision(18, 2);
        _ = builder.Property(e => e.NetInterest).HasPrecision(18, 2);
        _ = builder.Property(e => e.WithholdingTaxAmount).HasPrecision(18, 2);
        _ = builder.Property(e => e.NoteType).HasMaxLength(12).IsRequired();
        _ = builder.Property(e => e.NoteNumber).HasMaxLength(60).IsRequired();
        _ = builder.Property(e => e.SafeHarbourStatus).HasMaxLength(16).IsRequired();
        _ = builder.Property(e => e.SafeHarbourDetail);
        _ = builder.HasOne<FxCashPoolLiquidation>().WithMany().HasForeignKey(e => e.LiquidationId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<FxCashPoolParticipant>().WithMany().HasForeignKey(e => e.ParticipantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.TenantId, e.LiquidationId });
    }
}
