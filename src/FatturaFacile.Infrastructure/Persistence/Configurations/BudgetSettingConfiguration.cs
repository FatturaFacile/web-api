// <copyright file="BudgetSettingConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Budgeting;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="BudgetSetting"/> to the Laravel table "budget_settings".</summary>
public sealed class BudgetSettingConfiguration : IEntityTypeConfiguration<BudgetSetting>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<BudgetSetting> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("budget_settings");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.AmberThresholdPercent).HasPrecision(7, 2);
        _ = builder.Property(e => e.RedThresholdPercent).HasPrecision(7, 2);
        _ = builder.Property(e => e.OverrideValidityDays);
        _ = builder.HasIndex(e => e.TenantId).IsUnique();
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
    }
}
