// <copyright file="PreservationPeriodicCheckConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.DigitalPreservation;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="PreservationPeriodicCheck"/> to the preservation_periodic_checks table.</summary>
public sealed class PreservationPeriodicCheckConfiguration : IEntityTypeConfiguration<PreservationPeriodicCheck>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<PreservationPeriodicCheck> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("preservation_periodic_checks");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.BatchId);
        _ = builder.Property(e => e.CheckType).HasMaxLength(20);
        _ = builder.Property(e => e.Passed);
        _ = builder.Property(e => e.FilesChecked);
        _ = builder.Property(e => e.FilesFailed);
        _ = builder.Property(e => e.DetailsJson);
        _ = builder.Property(e => e.PerformedAt);
        _ = builder.Property(e => e.PerformedBy);
        _ = builder.HasIndex(e => new { e.TenantId, e.BatchId });
    }
}
