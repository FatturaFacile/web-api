// <copyright file="ConnectorCheckConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Observability;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="ConnectorCheck"/> to "observability_connector_checks".</summary>
public sealed class ConnectorCheckConfiguration : IEntityTypeConfiguration<ConnectorCheck>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<ConnectorCheck> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("observability_connector_checks");
        _ = builder.HasKey(e => e.Id);
        _ = builder.Property(e => e.Id).ValueGeneratedNever();
        _ = builder.Property(e => e.ConnectorKey).HasMaxLength(40).IsRequired();
        _ = builder.Property(e => e.Error).HasMaxLength(255);
        _ = builder.HasIndex(e => new { e.ConnectorKey, e.CheckedAt }).HasDatabaseName("obs_checks_key_checked_idx");
    }
}
