// <copyright file="BudgetActualVolumeConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Budgeting;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="BudgetActualVolume"/> to the Laravel table "budget_actual_volumes".</summary>
public sealed class BudgetActualVolumeConfiguration : IEntityTypeConfiguration<BudgetActualVolume>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<BudgetActualVolume> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("budget_actual_volumes");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.AccountId);
        _ = builder.Property(e => e.CostCenterId);
        _ = builder.Property(e => e.ProjectId);
        _ = builder.Property(e => e.Month).HasMaxLength(7).IsRequired();
        _ = builder.Property(e => e.Quantity).HasPrecision(18, 3);
        _ = builder.Property(e => e.Notes).HasMaxLength(500);
        _ = builder.HasIndex(e => new { e.TenantId, e.AccountId, e.Month });
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
    }
}
