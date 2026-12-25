// <copyright file="HealthExpenseSettingConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.HealthExpenses;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="HealthExpenseSetting"/> to the health_expense_settings table.</summary>
public sealed class HealthExpenseSettingConfiguration : IEntityTypeConfiguration<HealthExpenseSetting>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<HealthExpenseSetting> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("health_expense_settings");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.IsEnabled);
        _ = builder.Property(e => e.SubjectType).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.OwnerFiscalCodeProtected);
        _ = builder.Property(e => e.RegionCode).HasMaxLength(3);
        _ = builder.Property(e => e.AslCode).HasMaxLength(3);
        _ = builder.Property(e => e.SsaCode).HasMaxLength(6);
        _ = builder.HasIndex(e => e.TenantId).IsUnique().HasFilter("deleted_at IS NULL");
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
    }
}
