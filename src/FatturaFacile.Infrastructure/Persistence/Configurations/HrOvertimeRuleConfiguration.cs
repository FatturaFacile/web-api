// <copyright file="HrOvertimeRuleConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.HumanResources;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="OvertimeRule"/> to the hr_overtime_rules table.</summary>
public sealed class HrOvertimeRuleConfiguration : IEntityTypeConfiguration<OvertimeRule>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<OvertimeRule> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("hr_overtime_rules");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.Code).HasMaxLength(40).IsRequired();
        _ = builder.Property(e => e.Name).HasMaxLength(150).IsRequired();
        _ = builder.Property(e => e.Basis).HasMaxLength(10).IsRequired();
        _ = builder.Property(e => e.ThresholdMinutes);
        _ = builder.Property(e => e.PremiumPercent).HasPrecision(6, 2);
        _ = builder.Property(e => e.WageTypeCode).HasMaxLength(20);
        _ = builder.Property(e => e.Priority);
        _ = builder.Property(e => e.ValidFrom);
        _ = builder.Property(e => e.ValidTo);
        _ = builder.Property(e => e.IsActive);
        _ = builder.Property(e => e.SourceReference).HasMaxLength(500);
        _ = builder.Property(e => e.TimeBankEligible);
        _ = builder.Property(e => e.TimeBankCreditPercent).HasPrecision(6, 2);
        _ = builder.HasIndex(e => new { e.TenantId, e.Code }).IsUnique().HasFilter("deleted_at IS NULL");
    }
}
