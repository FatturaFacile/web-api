// <copyright file="QualitySpcSampleConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Quality;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="QualitySpcSample"/>.</summary>
public sealed class QualitySpcSampleConfiguration : IEntityTypeConfiguration<QualitySpcSample>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<QualitySpcSample> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("qms_spc_samples");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.CharacteristicId);
        _ = builder.Property(e => e.SampledAt);
        _ = builder.Property(e => e.Lot).HasMaxLength(80);
        _ = builder.Property(e => e.Measurements).HasMaxLength(1000).IsRequired();
        _ = builder.Property(e => e.Mean).HasPrecision(18, 5);
        _ = builder.Property(e => e.Range).HasPrecision(18, 5);
        _ = builder.Property(e => e.InstrumentId);
        _ = builder.Property(e => e.RecordedBy);
        _ = builder.HasIndex(e => new { e.TenantId, e.CharacteristicId, e.SampledAt });
        _ = builder.HasIndex(e => new { e.TenantId, e.InstrumentId, e.SampledAt });
    }
}
