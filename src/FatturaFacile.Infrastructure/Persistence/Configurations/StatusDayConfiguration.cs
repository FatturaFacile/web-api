// <copyright file="StatusDayConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Observability;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="StatusDay"/> to "observability_status_daily".</summary>
public sealed class StatusDayConfiguration : IEntityTypeConfiguration<StatusDay>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<StatusDay> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("observability_status_daily");
        _ = builder.HasKey(e => e.Id);
        _ = builder.Property(e => e.Id).ValueGeneratedNever();
        _ = builder.Property(e => e.Component).HasMaxLength(40).IsRequired();
        _ = builder.HasIndex(e => new { e.Component, e.Day }).HasDatabaseName("obs_status_day_unique").IsUnique();
    }
}
