// <copyright file="CorporateIntercompanyTransactionConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.CorporateGroup;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="CorporateIntercompanyTransaction"/> to "intercompany_transactions".</summary>
public sealed class CorporateIntercompanyTransactionConfiguration : IEntityTypeConfiguration<CorporateIntercompanyTransaction>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<CorporateIntercompanyTransaction> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("intercompany_transactions");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.Reference).HasMaxLength(60).IsRequired();
        _ = builder.Property(e => e.TransactionType).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.TransactionDate);
        _ = builder.Property(e => e.Currency).HasMaxLength(3).IsRequired();
        _ = builder.Property(e => e.NetAmount).HasPrecision(18, 4);
        _ = builder.Property(e => e.TaxAmount).HasPrecision(18, 4);
        _ = builder.Property(e => e.GrossAmount).HasPrecision(18, 4);
        _ = builder.Property(e => e.Description).HasMaxLength(500).IsRequired();
        _ = builder.Property(e => e.Status).HasMaxLength(20).IsRequired().IsConcurrencyToken();
        _ = builder.Property(e => e.SellerCompanyId);
        _ = builder.Property(e => e.BuyerCompanyId);
        _ = builder.Property(e => e.SellerJournalEntryId);
        _ = builder.Property(e => e.BuyerJournalEntryId);
        _ = builder.Property(e => e.CancelledOn);
        _ = builder.HasIndex(e => new { e.TenantId, e.TransactionDate });
        _ = builder.HasIndex(e => e.SellerCompanyId);
        _ = builder.HasIndex(e => e.BuyerCompanyId);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
    }
}
