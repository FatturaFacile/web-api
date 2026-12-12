// <copyright file="BankAccountBalanceConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Banking;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Treasury;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="BankAccountBalance"/> to the Laravel table "bank_account_balances".
/// </summary>
public sealed class BankAccountBalanceConfiguration : IEntityTypeConfiguration<BankAccountBalance>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<BankAccountBalance> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("bank_account_balances");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.BankAccountId).IsRequired();
        _ = builder.Property(e => e.BalanceDate).IsRequired();
        _ = builder.Property(e => e.LedgerBalance).HasPrecision(15, 2);
        _ = builder.Property(e => e.AvailableBalance).HasPrecision(15, 2);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<BankAccount>().WithMany().HasForeignKey(e => e.BankAccountId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.BankAccountId, e.BalanceDate });
    }
}
