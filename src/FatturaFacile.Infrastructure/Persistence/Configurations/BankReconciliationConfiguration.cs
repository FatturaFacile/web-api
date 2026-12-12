// <copyright file="BankReconciliationConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Banking;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Treasury;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="BankReconciliation"/> to the Laravel table "bank_reconciliations".
/// </summary>
public sealed class BankReconciliationConfiguration : IEntityTypeConfiguration<BankReconciliation>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<BankReconciliation> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("bank_reconciliations");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.BankAccountId).IsRequired();
        _ = builder.Property(e => e.ReconciliationNumber).HasMaxLength(BankReconciliation.NumberMaxLength).IsRequired();
        _ = builder.Property(e => e.PeriodStartDate).IsRequired();
        _ = builder.Property(e => e.PeriodEndDate).IsRequired();
        _ = builder.Property(e => e.BankStatementBalance).HasPrecision(15, 2);
        _ = builder.Property(e => e.GlBookBalance).HasPrecision(15, 2);
        _ = builder.Property(e => e.DifferenceAmount).HasPrecision(15, 2);
        _ = builder.Property(e => e.Status).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.ApprovedBy);
        _ = builder.Property(e => e.ApprovedAt);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<BankAccount>().WithMany().HasForeignKey(e => e.BankAccountId).OnDelete(DeleteBehavior.Restrict);
        _ = builder.HasIndex(e => e.ReconciliationNumber);
        _ = builder.HasIndex(e => new { e.TenantId, e.BankAccountId, e.PeriodEndDate });
    }
}
