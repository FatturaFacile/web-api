// <copyright file="LedgerBudgetLineConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="LedgerBudgetLine"/> to the Laravel table "gl_budget_lines": the lines go with their budget.
/// </summary>
public sealed class LedgerBudgetLineConfiguration : IEntityTypeConfiguration<LedgerBudgetLine>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<LedgerBudgetLine> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("gl_budget_lines");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(l => l.TenantId);
        _ = builder.Property(l => l.BudgetId).IsRequired();
        _ = builder.Property(l => l.AccountId).IsRequired();
        _ = builder.Property(l => l.CostCenterId);
        _ = builder.Property(l => l.PeriodNumber);
        _ = builder.Property(l => l.Amount).HasPrecision(18, LedgerBudgetLine.AmountDecimals);

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(l => l.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<LedgerBudget>().WithMany().HasForeignKey(l => l.BudgetId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<LedgerAccount>().WithMany().HasForeignKey(l => l.AccountId).OnDelete(DeleteBehavior.Restrict);
        _ = builder.HasOne<CostCenter>().WithMany().HasForeignKey(l => l.CostCenterId).OnDelete(DeleteBehavior.Restrict);
        _ = builder.HasIndex(l => new { l.BudgetId, l.PeriodNumber });
    }
}
