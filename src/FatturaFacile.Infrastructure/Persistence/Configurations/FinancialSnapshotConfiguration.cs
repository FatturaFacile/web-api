// <copyright file="FinancialSnapshotConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Controlling;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="FinancialSnapshot"/> to the Laravel table "bi_financial_snapshots".</summary>
public sealed class FinancialSnapshotConfiguration : IEntityTypeConfiguration<FinancialSnapshot>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<FinancialSnapshot> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("bi_financial_snapshots");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.SnapshotDate);
        _ = builder.Property(e => e.FiscalYear);
        _ = builder.Property(e => e.FiscalMonth);
        _ = builder.Property(e => e.AccountsReceivableBalance).HasPrecision(18, 4);
        _ = builder.Property(e => e.OverdueReceivablesBalance).HasPrecision(18, 4);
        _ = builder.Property(e => e.AccountsPayableBalance).HasPrecision(18, 4);
        _ = builder.Property(e => e.InventoryValuationBalance).HasPrecision(18, 4);
        _ = builder.Property(e => e.CashAndBankBalance).HasPrecision(18, 4);
        _ = builder.Property(e => e.NetWorkingCapital).HasPrecision(18, 4);
        _ = builder.Property(e => e.CreditSalesPeriod).HasPrecision(18, 4);
        _ = builder.Property(e => e.CreditPurchasesPeriod).HasPrecision(18, 4);
        _ = builder.Property(e => e.CogsPeriod).HasPrecision(18, 4);
        _ = builder.HasIndex(e => new { e.TenantId, e.SnapshotDate }).IsUnique().HasFilter("deleted_at IS NULL");
    }
}
