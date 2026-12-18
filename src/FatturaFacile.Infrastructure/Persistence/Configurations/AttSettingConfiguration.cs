// <copyright file="AttSettingConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Attendance;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="AttSetting"/>.</summary>
public sealed class AttSettingConfiguration : IEntityTypeConfiguration<AttSetting>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<AttSetting> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("att_settings");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.DefaultCountryRegime).HasMaxLength(2).IsRequired();
        _ = builder.Property(e => e.StandardDailyMinutes);
        _ = builder.Property(e => e.StandardWeeklyMinutes);
        _ = builder.Property(e => e.AnnualOvertimeCapMinutes);
        _ = builder.Property(e => e.GeofenceEnforcementMode).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.GpsPrivacyDisclosureKey).HasMaxLength(120).IsRequired();
        _ = builder.Property(e => e.RetentionLockYears);
        _ = builder.HasIndex(e => e.TenantId).IsUnique().HasFilter("deleted_at IS NULL");
    }
}
