// <copyright file="PreservationConfigurationConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.DigitalPreservation;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="PreservationConfiguration"/> to the preservation_configurations table.</summary>
public sealed class PreservationConfigurationConfiguration : IEntityTypeConfiguration<PreservationConfiguration>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<PreservationConfiguration> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("preservation_configurations");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.Jurisdiction).HasMaxLength(10);
        _ = builder.Property(e => e.Provider).HasMaxLength(30);
        _ = builder.Property(e => e.Credentials);
        _ = builder.Property(e => e.PreservationOfficerName).HasMaxLength(200);
        _ = builder.Property(e => e.PreservationOfficerTaxCode).HasMaxLength(32);
        _ = builder.Property(e => e.TsaUrl).HasMaxLength(500);
        _ = builder.Property(e => e.TsaCredentials);
        _ = builder.Property(e => e.AutoSealFrequency).HasMaxLength(20);
        _ = builder.Property(e => e.DefaultRetentionYears);
        _ = builder.Property(e => e.IsActive);
        _ = builder.HasIndex(e => e.TenantId);
    }
}
