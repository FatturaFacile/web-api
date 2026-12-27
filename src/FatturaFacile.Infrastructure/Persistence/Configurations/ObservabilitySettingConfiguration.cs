// <copyright file="ObservabilitySettingConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Observability;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="ObservabilitySetting"/> to "observability_settings".</summary>
public sealed class ObservabilitySettingConfiguration : IEntityTypeConfiguration<ObservabilitySetting>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<ObservabilitySetting> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("observability_settings");
        _ = builder.HasKey(e => e.Id);
        _ = builder.Property(e => e.Id).ValueGeneratedNever();
        _ = builder.Property(e => e.Key).HasMaxLength(64).IsRequired();
        _ = builder.Property(e => e.ValueJson).IsRequired();
        _ = builder.HasIndex(e => e.Key).IsUnique().HasDatabaseName("obs_settings_key_unique");
    }
}
