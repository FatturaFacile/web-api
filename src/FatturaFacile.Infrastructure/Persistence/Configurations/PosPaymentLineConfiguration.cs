// <copyright file="PosPaymentLineConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.PointOfSale;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>The mapping of <see cref="PosPaymentLine"/>.</summary>
public sealed class PosPaymentLineConfiguration : IEntityTypeConfiguration<PosPaymentLine>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<PosPaymentLine> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("pos_payment_lines");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(e => e.PosOrderId);
        _ = builder.Property(e => e.TenderType).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.Amount).HasPrecision(15, 2);
        _ = builder.Property(e => e.CashTendered).HasPrecision(15, 2);
        _ = builder.Property(e => e.ChangeGiven).HasPrecision(15, 2);
        _ = builder.Property(e => e.TerminalTransactionRef).HasMaxLength(80);
        _ = builder.Property(e => e.GiftCardCode).HasMaxLength(64);
        _ = builder.Property(e => e.LoyaltyPointsRedeemed).HasPrecision(15, 2);
        _ = builder.HasIndex(e => new { e.PosOrderId, e.TenderType });
    }
}
