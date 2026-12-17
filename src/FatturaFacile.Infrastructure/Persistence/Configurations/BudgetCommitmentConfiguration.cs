// <copyright file="BudgetCommitmentConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Budgeting;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="BudgetCommitment"/> to the Laravel table "budget_commitments".</summary>
public sealed class BudgetCommitmentConfiguration : IEntityTypeConfiguration<BudgetCommitment>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<BudgetCommitment> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("budget_commitments");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.SourceType).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.SourceId);
        _ = builder.Property(e => e.SourceNumber).HasMaxLength(255);
        _ = builder.Property(e => e.ParentSourceId);
        _ = builder.Property(e => e.AccountId);
        _ = builder.Property(e => e.CostCenterId);
        _ = builder.Property(e => e.ProjectId);
        _ = builder.Property(e => e.FiscalYear);
        _ = builder.Property(e => e.Period);
        _ = builder.Property(e => e.CommitmentDate);
        _ = builder.Property(e => e.Currency).HasMaxLength(3).IsRequired();
        _ = builder.Property(e => e.Amount).HasPrecision(18, 2);
        _ = builder.Property(e => e.ConsumedAmount).HasPrecision(18, 2);
        _ = builder.Property(e => e.ReleasedAmount).HasPrecision(18, 2);
        _ = builder.Property(e => e.Status).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.ReleaseReason).HasMaxLength(100);
        _ = builder.Property(e => e.ClosedAt);
        _ = builder.Ignore(e => e.OpenAmount);
        _ = builder.HasIndex(e => new { e.TenantId, e.SourceType, e.SourceId }).IsUnique();
        _ = builder.HasIndex(e => new { e.TenantId, e.FiscalYear, e.Status });
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
    }
}
