// <copyright file="ConnectorStatusConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Observability;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="ConnectorStatus"/> to "observability_connector_statuses".</summary>
public sealed class ConnectorStatusConfiguration : IEntityTypeConfiguration<ConnectorStatus>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<ConnectorStatus> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("observability_connector_statuses");
        _ = builder.HasKey(e => e.Id);
        _ = builder.Property(e => e.Id).ValueGeneratedNever();
        _ = builder.Property(e => e.ConnectorKey).HasMaxLength(40).IsRequired();
        _ = builder.Property(e => e.Status).HasMaxLength(ConnectorStates.MaxLength).IsRequired();
        _ = builder.Property(e => e.MaintenanceMessage).HasMaxLength(255);
        _ = builder.Property(e => e.LastError).HasMaxLength(255);
        _ = builder.HasIndex(e => e.ConnectorKey).IsUnique().HasDatabaseName("obs_statuses_key_unique");
    }
}
