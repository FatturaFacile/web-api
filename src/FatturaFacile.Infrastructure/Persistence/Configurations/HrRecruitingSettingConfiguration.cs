// <copyright file="HrRecruitingSettingConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.HumanResources;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="RecruitingSetting"/> to the hr_recruiting_settings table.</summary>
public sealed class HrRecruitingSettingConfiguration : IEntityTypeConfiguration<RecruitingSetting>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<RecruitingSetting> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("hr_recruiting_settings");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.RetentionDays);
        _ = builder.HasIndex(e => e.TenantId).IsUnique().HasFilter("deleted_at IS NULL");
    }
}
