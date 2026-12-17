// <copyright file="QualityCalibrationConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Quality;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="QualityCalibration"/>.</summary>
public sealed class QualityCalibrationConfiguration : IEntityTypeConfiguration<QualityCalibration>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<QualityCalibration> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("qms_calibrations");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.InstrumentId);
        _ = builder.Property(e => e.CalibratedOn);
        _ = builder.Property(e => e.NextDueOn);
        _ = builder.Property(e => e.Result).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.AsFoundError).HasPrecision(18, 5);
        _ = builder.Property(e => e.AsLeftError).HasPrecision(18, 5);
        _ = builder.Property(e => e.Laboratory).HasMaxLength(160);
        _ = builder.Property(e => e.ExpandedUncertainty).HasPrecision(18, 6);
        _ = builder.Property(e => e.CoverageFactor).HasPrecision(18, 3);
        _ = builder.Property(e => e.ReferenceStandard).HasMaxLength(160);
        _ = builder.Property(e => e.TraceabilityReference).HasMaxLength(160);
        _ = builder.Property(e => e.DecisionRule).HasMaxLength(30);
        _ = builder.Property(e => e.CertificateNumber).HasMaxLength(80);
        _ = builder.Property(e => e.PerformedBy);
        _ = builder.Property(e => e.NonconformityId);
        _ = builder.Property(e => e.Notes).HasMaxLength(2000);
        _ = builder.HasIndex(e => new { e.TenantId, e.InstrumentId, e.CalibratedOn });
    }
}
