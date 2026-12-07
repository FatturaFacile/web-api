// <copyright file="BankReconciliationRuleConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Banking;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="BankReconciliationRule"/> to "bank_reconciliation_rules".
/// </summary>
public sealed class BankReconciliationRuleConfiguration : IEntityTypeConfiguration<BankReconciliationRule>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<BankReconciliationRule> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("bank_reconciliation_rules");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(r => r.TenantId);
        _ = builder.Property(r => r.Name).HasMaxLength(BankReconciliationRule.NameMaxLength).IsRequired();
        _ = builder.Property(r => r.Priority);
        _ = builder.Property(r => r.IsActive);
        _ = builder.Property(r => r.Direction).HasMaxLength(10);
        _ = builder.Property(r => r.ExpectedAmount).HasPrecision(18, 2);
        _ = builder.Property(r => r.AmountTolerance).HasPrecision(18, 2);
        _ = builder.Property(r => r.MinAmount).HasPrecision(18, 2);
        _ = builder.Property(r => r.MaxAmount).HasPrecision(18, 2);
        _ = builder.Property(r => r.ReferenceContains).HasMaxLength(BankReconciliationRule.TextMaxLength);
        _ = builder.Property(r => r.DescriptionContains).HasMaxLength(BankReconciliationRule.TextMaxLength);
        _ = builder.Property(r => r.CounterpartyIban).HasMaxLength(BankAccount.IbanMaxLength + 10);
        _ = builder.Property(r => r.CounterpartyNameContains).HasMaxLength(BankReconciliationRule.TextMaxLength);
        _ = builder.Property(r => r.Category).HasMaxLength(50).IsRequired();
        _ = builder.Property(r => r.LedgerAccountCode).HasMaxLength(BankingVocabulary.LedgerAccountCodeMaxLength);

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(r => r.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(r => new { r.TenantId, r.Priority });
    }
}
