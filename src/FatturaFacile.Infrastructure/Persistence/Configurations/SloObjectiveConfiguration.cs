// <copyright file="SloObjectiveConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Observability;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="SloObjective"/> to "observability_slo_objectives".</summary>
public sealed class SloObjectiveConfiguration : IEntityTypeConfiguration<SloObjective>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<SloObjective> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("observability_slo_objectives");
        _ = builder.HasKey(e => e.Id);
        _ = builder.Property(e => e.Id).ValueGeneratedNever();
        _ = builder.Property(e => e.Component).HasMaxLength(40).IsRequired();
        _ = builder.HasIndex(e => e.Component).HasDatabaseName("obs_slo_component_unique").IsUnique();
    }
}
