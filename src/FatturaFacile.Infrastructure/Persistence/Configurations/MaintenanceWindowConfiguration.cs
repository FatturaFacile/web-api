// <copyright file="MaintenanceWindowConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Observability;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="MaintenanceWindow"/> to "observability_maintenance_windows".</summary>
public sealed class MaintenanceWindowConfiguration : IEntityTypeConfiguration<MaintenanceWindow>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<MaintenanceWindow> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("observability_maintenance_windows");
        _ = builder.HasKey(e => e.Id);
        _ = builder.Property(e => e.Id).ValueGeneratedNever();
        _ = builder.Property(e => e.Title).HasMaxLength(190).IsRequired();
        _ = builder.Property(e => e.Message).HasMaxLength(4000);
        _ = builder.Property(e => e.ComponentsJson).HasMaxLength(400).IsRequired();
        _ = builder.HasIndex(e => e.EndsAt).HasDatabaseName("obs_maintenance_ends_idx");
    }
}
