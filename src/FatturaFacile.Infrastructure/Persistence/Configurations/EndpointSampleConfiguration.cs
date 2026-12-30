// <copyright file="EndpointSampleConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Observability;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="EndpointSample"/> to "observability_endpoint_samples".</summary>
public sealed class EndpointSampleConfiguration : IEntityTypeConfiguration<EndpointSample>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<EndpointSample> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("observability_endpoint_samples");
        _ = builder.HasKey(e => e.Id);
        _ = builder.Property(e => e.Id).ValueGeneratedNever();
        _ = builder.Property(e => e.Method).HasMaxLength(10).IsRequired();
        _ = builder.Property(e => e.Route).HasMaxLength(190).IsRequired();
        _ = builder.Property(e => e.TraceId).HasMaxLength(32);
        _ = builder.Property(e => e.CorrelationId).HasMaxLength(64);
        _ = builder.HasIndex(e => new { e.CapturedAt, e.Route }).HasDatabaseName("obs_samples_captured_idx");
    }
}
