// <copyright file="BudgetDriverConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Budgeting;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="BudgetDriver"/> to the Laravel table "budget_drivers".</summary>
public sealed class BudgetDriverConfiguration : IEntityTypeConfiguration<BudgetDriver>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<BudgetDriver> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("budget_drivers");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.VersionId);
        _ = builder.Property(e => e.Name).HasMaxLength(160).IsRequired();
        _ = builder.Property(e => e.AccountId);
        _ = builder.Property(e => e.CostCenterId);
        _ = builder.Property(e => e.ProjectId);
        _ = builder.Property(e => e.Quantity).HasPrecision(18, 3);
        _ = builder.Property(e => e.Rate).HasPrecision(18, 4);
        _ = builder.Property(e => e.SpreadMethod).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.PercentagesJson).HasColumnName("percentages");
        _ = builder.Property(e => e.StartPeriod);
        _ = builder.Property(e => e.EndPeriod);
        _ = builder.Property(e => e.IsActive);
        _ = builder.HasOne<BudgetVersion>().WithMany().HasForeignKey(e => e.VersionId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.VersionId, e.IsActive });
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
    }
}
