// <copyright file="RetailGiftCardTransactionConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.FiscalRetail;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>The mapping of <see cref="RetailGiftCardTransaction"/>.</summary>
public sealed class RetailGiftCardTransactionConfiguration : IEntityTypeConfiguration<RetailGiftCardTransaction>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<RetailGiftCardTransaction> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("retail_gift_card_transactions");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.GiftCardId);
        _ = builder.Property(e => e.Type).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.Amount).HasPrecision(15, 2);
        _ = builder.Property(e => e.BalanceAfter).HasPrecision(15, 2);
        _ = builder.Property(e => e.PosSaleId);
        _ = builder.Property(e => e.UserId);
        _ = builder.Property(e => e.Note).HasMaxLength(190);
        _ = builder.HasOne<RetailGiftCard>().WithMany().HasForeignKey(e => e.GiftCardId).OnDelete(DeleteBehavior.Cascade);
    }
}
