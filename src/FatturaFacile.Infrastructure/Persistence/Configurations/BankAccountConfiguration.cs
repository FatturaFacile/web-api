// <copyright file="BankAccountConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Banking;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="BankAccount"/> to "bank_accounts". The ledger account link ("gl_account_id") is cleared when the ledger
/// account is deleted.
/// </summary>
public sealed class BankAccountConfiguration : IEntityTypeConfiguration<BankAccount>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<BankAccount> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("bank_accounts");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(a => a.TenantId);
        _ = builder.Property(a => a.BankName).HasMaxLength(BankAccount.BankNameMaxLength).IsRequired();
        _ = builder.Property(a => a.Iban).HasMaxLength(BankAccount.IbanMaxLength).IsRequired();
        _ = builder.Property(a => a.Currency).HasMaxLength(3).IsRequired();
        _ = builder.Property(a => a.GlAccountId);
        _ = builder.Property(a => a.IsDefault);
        _ = builder.Property(a => a.IsActive);
        _ = builder.Property(a => a.OpeningBalance).HasPrecision(18, 2);
        _ = builder.Property(a => a.BranchName).HasMaxLength(150);
        _ = builder.Property(a => a.BicSwift).HasMaxLength(11);
        _ = builder.Property(a => a.QrIban).HasMaxLength(BankAccount.IbanMaxLength);
        _ = builder.Property(a => a.QrIid).HasMaxLength(5);
        _ = builder.Property(a => a.BesrId).HasMaxLength(9);
        _ = builder.Property(a => a.PreferredPainVersion).HasMaxLength(2);
        _ = builder.Property(a => a.ReconciliationTolerance).HasPrecision(15, 2);
        _ = builder.Property(a => a.ReconciliationMaxFee).HasPrecision(15, 2);
        _ = builder.Property(a => a.AccountNumber).HasMaxLength(50);
        _ = builder.Property(a => a.AccountType).HasMaxLength(20).IsRequired();
        _ = builder.Property(a => a.OverdraftLimit).HasPrecision(15, 2);
        _ = builder.Property(a => a.CreditLineLimit).HasPrecision(15, 2);
        _ = builder.Property(a => a.CurrentBalance).HasPrecision(15, 2);
        _ = builder.Property(a => a.AvailableBalance).HasPrecision(15, 2);
        _ = builder.Property(a => a.CastellettoCeiling).HasPrecision(16, 2);
        _ = builder.Ignore(a => a.IsPoolHeader);

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(a => a.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<LedgerAccount>().WithMany().HasForeignKey(a => a.GlAccountId).OnDelete(DeleteBehavior.SetNull);
        _ = builder.HasIndex(a => a.Iban);
    }
}
