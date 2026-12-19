// <copyright file="RecSettingsConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.HumanResources;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="RecruitingCareersSettings"/> to the rec_settings table.</summary>
public sealed class RecSettingsConfiguration : IEntityTypeConfiguration<RecruitingCareersSettings>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<RecruitingCareersSettings> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("rec_settings");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.CareersSlug).HasMaxLength(60);
        _ = builder.Property(e => e.CareersEnabled);
        _ = builder.Property(e => e.CompanyName).HasMaxLength(150);
        _ = builder.Property(e => e.Intro).IsRequired();
        _ = builder.Property(e => e.PrivacyNotice).IsRequired();
        _ = builder.Property(e => e.PrivacyPolicyUrl).HasMaxLength(255);
        _ = builder.Property(e => e.ConsentTextVersion).HasMaxLength(60).IsRequired();
        _ = builder.Property(e => e.RetentionDefaultMonths);
        _ = builder.Property(e => e.Pipeline).IsRequired();
        _ = builder.HasIndex(e => e.TenantId).IsUnique().HasFilter("deleted_at IS NULL");
        _ = builder.HasIndex(e => e.CareersSlug).IsUnique().HasFilter("deleted_at IS NULL AND careers_slug IS NOT NULL");
    }
}
