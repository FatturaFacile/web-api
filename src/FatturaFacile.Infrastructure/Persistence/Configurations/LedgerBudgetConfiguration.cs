// <copyright file="LedgerBudgetConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="LedgerBudget"/> to the Laravel table "gl_budgets". The name is unique per fiscal year only for the first version
/// (checked when a budget is created), so there is no unique index.
/// </summary>
public sealed class LedgerBudgetConfiguration : IEntityTypeConfiguration<LedgerBudget>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<LedgerBudget> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("gl_budgets");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(b => b.TenantId);
        _ = builder.Property(b => b.CompanyId);
        _ = builder.Property(b => b.FiscalYearId).IsRequired();
        _ = builder.Property(b => b.Name).HasMaxLength(LedgerBudget.NameMaxLength).IsRequired();
        _ = builder.Property(b => b.Version);
        _ = builder.Property(b => b.Status).HasMaxLength(BudgetStatuses.MaxLength).IsRequired();
        _ = builder.Property(b => b.Notes).HasMaxLength(LedgerBudget.NotesMaxLength);
        _ = builder.Property(b => b.ApprovedBy);
        _ = builder.Property(b => b.ApprovedAt);

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(b => b.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<FiscalYear>().WithMany().HasForeignKey(b => b.FiscalYearId).OnDelete(DeleteBehavior.Restrict);
        _ = builder.HasIndex(b => b.TenantId);
        _ = builder.HasIndex(b => b.CompanyId);
        _ = builder.HasIndex(b => b.Status);
    }
}
