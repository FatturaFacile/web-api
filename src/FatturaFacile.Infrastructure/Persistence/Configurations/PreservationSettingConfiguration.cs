// <copyright file="PreservationSettingConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.DocumentTrust;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="PreservationSetting"/> to the preservation_settings table.</summary>
public sealed class PreservationSettingConfiguration : IEntityTypeConfiguration<PreservationSetting>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<PreservationSetting> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("preservation_settings");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.RetentionYearsJson);
        _ = builder.Property(e => e.RetentionConfirmedAt);
        _ = builder.Property(e => e.RetentionConfirmedBy);
        _ = builder.Property(e => e.Notes).HasMaxLength(1000);
        _ = builder.Property(e => e.TsaUrl).HasMaxLength(2048);
        _ = builder.Property(e => e.TsaUsername);
        _ = builder.Property(e => e.TsaPassword);
        _ = builder.Property(e => e.TsaProviderName).HasMaxLength(120);
        _ = builder.Property(e => e.TsaDeclaredQualified);
        _ = builder.HasIndex(e => e.TenantId);
    }
}
