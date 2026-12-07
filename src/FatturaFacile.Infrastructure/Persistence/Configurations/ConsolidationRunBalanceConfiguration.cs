// <copyright file="ConsolidationRunBalanceConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="ConsolidationRunBalance"/> to the Laravel table "gl_consolidation_run_balances": the balances go with their run.
/// </summary>
public sealed class ConsolidationRunBalanceConfiguration : IEntityTypeConfiguration<ConsolidationRunBalance>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<ConsolidationRunBalance> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("gl_consolidation_run_balances");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(b => b.TenantId);
        _ = builder.Property(b => b.RunId).IsRequired();
        _ = builder.Property(b => b.MemberTenantId).IsRequired();
        _ = builder.Property(b => b.AccountId);
        _ = builder.Property(b => b.AccountCode).HasMaxLength(ConsolidationGroup.CodeMaxLength).IsRequired();
        _ = builder.Property(b => b.AccountName).HasMaxLength(ConsolidationAccountMapping.NameMaxLength).IsRequired();
        _ = builder.Property(b => b.AccountType).HasMaxLength(ConsolidationVocabulary.ValueMaxLength).IsRequired();
        _ = builder.Property(b => b.NormalBalance).HasMaxLength(ConsolidationVocabulary.ValueMaxLength).IsRequired();
        _ = builder.Property(b => b.ConsolidationMethod).HasMaxLength(ConsolidationVocabulary.ValueMaxLength).IsRequired();
        _ = builder.Property(b => b.OwnershipPercentage).HasPrecision(18, ConsolidationRunBalance.AmountDecimals);
        _ = builder.Property(b => b.LocalCurrency).HasMaxLength(ConsolidationGroup.CurrencyLength).IsRequired();
        _ = builder.Property(b => b.LocalNet).HasPrecision(18, ConsolidationRunBalance.AmountDecimals);
        _ = builder.Property(b => b.RateBasis).HasMaxLength(ConsolidationVocabulary.ValueMaxLength).IsRequired();
        _ = builder.Property(b => b.Rate).HasPrecision(18, ConsolidationRunBalance.RateDecimals);
        _ = builder.Property(b => b.GroupNet).HasPrecision(18, ConsolidationRunBalance.AmountDecimals);
        _ = builder.Property(b => b.ConsolidatedShare).HasPrecision(18, ConsolidationRunBalance.AmountDecimals);
        _ = builder.Ignore(b => b.Contribution);

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(b => b.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<ConsolidationRun>().WithMany().HasForeignKey(b => b.RunId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(b => b.TenantId);
        _ = builder.HasIndex(b => new { b.RunId, b.MemberTenantId });
    }
}
