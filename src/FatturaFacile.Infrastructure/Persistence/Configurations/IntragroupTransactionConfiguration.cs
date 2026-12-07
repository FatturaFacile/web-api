// <copyright file="IntragroupTransactionConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="IntragroupTransaction"/> to the Laravel table "gl_intragroup_transactions": the transactions go with their group.
/// </summary>
public sealed class IntragroupTransactionConfiguration : IEntityTypeConfiguration<IntragroupTransaction>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<IntragroupTransaction> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("gl_intragroup_transactions");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(t => t.TenantId);
        _ = builder.Property(t => t.GroupId).IsRequired();
        _ = builder.Property(t => t.RelationId);
        _ = builder.Property(t => t.SellerTenantId).IsRequired();
        _ = builder.Property(t => t.BuyerTenantId).IsRequired();
        _ = builder.Property(t => t.AssetType).HasMaxLength(ConsolidationVocabulary.ValueMaxLength).IsRequired();
        _ = builder.Property(t => t.Description).HasMaxLength(IntragroupTransaction.DescriptionMaxLength);
        _ = builder.Property(t => t.TransactionDate);
        _ = builder.Property(t => t.SalePrice).HasPrecision(18, IntragroupTransaction.Decimals);
        _ = builder.Property(t => t.SellerCost).HasPrecision(18, IntragroupTransaction.Decimals);
        _ = builder.Property(t => t.MarginAmount).HasPrecision(18, IntragroupTransaction.Decimals);
        _ = builder.Property(t => t.RemainingPercentage).HasPrecision(18, IntragroupTransaction.Decimals);
        _ = builder.Property(t => t.OpeningRemainingPercentage).HasPrecision(18, IntragroupTransaction.Decimals);
        _ = builder.Property(t => t.UsefulLifeYears);
        _ = builder.Property(t => t.AssetAccountId).IsRequired();
        _ = builder.Property(t => t.ProfitAccountId).IsRequired();
        _ = builder.Property(t => t.DepreciationAccountId);
        _ = builder.Property(t => t.Currency).HasMaxLength(ConsolidationGroup.CurrencyLength).IsRequired();

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(t => t.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<ConsolidationGroup>().WithMany().HasForeignKey(t => t.GroupId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(t => t.TenantId);
        _ = builder.HasIndex(t => new { t.GroupId, t.TransactionDate });
    }
}
