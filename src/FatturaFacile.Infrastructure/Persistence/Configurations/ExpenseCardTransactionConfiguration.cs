// <copyright file="ExpenseCardTransactionConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ExpenseManagement;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="ExpenseCardTransaction"/> to the exm_card_transactions table.</summary>
public sealed class ExpenseCardTransactionConfiguration : IEntityTypeConfiguration<ExpenseCardTransaction>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<ExpenseCardTransaction> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("exm_card_transactions");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.CardAccountId);
        _ = builder.Property(e => e.ExternalId).HasMaxLength(80);
        _ = builder.Property(e => e.MerchantName).HasMaxLength(200);
        _ = builder.Property(e => e.TransactionDate);
        _ = builder.Property(e => e.PostingDate);
        _ = builder.Property(e => e.Amount).HasPrecision(15, 2);
        _ = builder.Property(e => e.Currency).HasMaxLength(3);
        _ = builder.Property(e => e.Status).HasMaxLength(20);
        _ = builder.Property(e => e.MatchedAmount).HasPrecision(15, 2);
        _ = builder.HasIndex(e => new { e.TenantId, e.Status });
        _ = builder.HasIndex(e => new { e.CardAccountId, e.ExternalId });
    }
}
