// <copyright file="CashPoolConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Banking;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Treasury;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="CashPool"/> to the Laravel table "cash_pools".
/// </summary>
public sealed class CashPoolConfiguration : IEntityTypeConfiguration<CashPool>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<CashPool> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("cash_pools");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.PoolName).HasMaxLength(CashPool.NameMaxLength).IsRequired();
        _ = builder.Property(e => e.PoolStructure).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.HeaderBankAccountId).IsRequired();
        _ = builder.Property(e => e.Currency).HasMaxLength(3).IsRequired();
        _ = builder.Property(e => e.SweepingFrequency).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.TargetBalanceFloor).HasPrecision(15, 2);
        _ = builder.Property(e => e.TargetBalanceCeiling).HasPrecision(15, 2);
        _ = builder.Property(e => e.IsActive);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<BankAccount>().WithMany().HasForeignKey(e => e.HeaderBankAccountId).OnDelete(DeleteBehavior.Restrict);
        _ = builder.HasIndex(e => e.HeaderBankAccountId);
    }
}
