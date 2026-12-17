// <copyright file="QualityCheckParameterConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Quality;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="QualityCheckParameter"/>.</summary>
public sealed class QualityCheckParameterConfiguration : IEntityTypeConfiguration<QualityCheckParameter>
{
    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<QualityCheckParameter> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("qms_control_plan_checks");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.ControlPlanId);
        _ = builder.Property(e => e.Sequence);
        _ = builder.Property(e => e.Name).HasMaxLength(190).IsRequired();
        _ = builder.Property(e => e.CheckType).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.NominalValue).HasPrecision(18, 5);
        _ = builder.Property(e => e.LowerLimit).HasPrecision(18, 5);
        _ = builder.Property(e => e.UpperLimit).HasPrecision(18, 5);
        _ = builder.Property(e => e.Unit).HasMaxLength(20);
        _ = builder.Property(e => e.IsCritical);
        _ = builder.Property(e => e.InstrumentType).HasMaxLength(80);
        _ = builder.HasIndex(e => new { e.ControlPlanId, e.Sequence });
    }
}
