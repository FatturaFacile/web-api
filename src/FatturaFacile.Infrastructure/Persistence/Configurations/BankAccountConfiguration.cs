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

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(a => a.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<LedgerAccount>().WithMany().HasForeignKey(a => a.GlAccountId).OnDelete(DeleteBehavior.SetNull);
        _ = builder.HasIndex(a => a.Iban);
    }
}
