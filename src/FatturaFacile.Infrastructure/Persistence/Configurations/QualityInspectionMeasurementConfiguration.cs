// <copyright file="QualityInspectionMeasurementConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Quality;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="QualityInspectionMeasurement"/>.</summary>
public sealed class QualityInspectionMeasurementConfiguration : IEntityTypeConfiguration<QualityInspectionMeasurement>
{
    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<QualityInspectionMeasurement> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("qms_inspection_measurements");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.InspectionId);
        _ = builder.Property(e => e.ParameterId);
        _ = builder.Property(e => e.SampleIndex);
        _ = builder.Property(e => e.MeasuredValue).HasPrecision(18, 5);
        _ = builder.Property(e => e.Passed);
        _ = builder.Property(e => e.Note).HasMaxLength(500);
        _ = builder.Property(e => e.AttachmentPath).HasMaxLength(500);
        _ = builder.Property(e => e.AttachmentName).HasMaxLength(255);
        _ = builder.Property(e => e.AttachmentMime).HasMaxLength(150);
        _ = builder.HasIndex(e => new { e.InspectionId, e.ParameterId, e.SampleIndex }).IsUnique().HasFilter("deleted_at IS NULL");
    }
}
