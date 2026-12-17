// <copyright file="QmcInspectionConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.QualityMaintenance;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="QmcInspection"/>.</summary>
public sealed class QmcInspectionConfiguration : IEntityTypeConfiguration<QmcInspection>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<QmcInspection> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("qmc_inspections");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.Number).HasMaxLength(40).IsRequired();
        _ = builder.Property(e => e.PlanId);
        _ = builder.Property(e => e.PlanRevision);
        _ = builder.Property(e => e.Type).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.Status).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.ComputedStatus).HasMaxLength(30);
        _ = builder.Property(e => e.LotNumber).HasMaxLength(80);
        _ = builder.Property(e => e.SerialNumber).HasMaxLength(80);
        _ = builder.Property(e => e.ReferenceType).HasMaxLength(30);
        _ = builder.Property(e => e.ReferenceId).HasMaxLength(64);
        _ = builder.Property(e => e.ReferenceLabel).HasMaxLength(200);
        _ = builder.Property(e => e.InspectorId);
        _ = builder.Property(e => e.InstrumentId);
        _ = builder.Property(e => e.InspectedAt);
        _ = builder.Property(e => e.QuantityInspected).HasPrecision(18, 6);
        _ = builder.Property(e => e.QuantityRejected).HasPrecision(18, 6);
        _ = builder.Property(e => e.DispositionNotes).HasMaxLength(5000);
        _ = builder.Property(e => e.OverriddenBy);
        _ = builder.Property(e => e.AutoNcr);
        _ = builder.Property(e => e.NcrId);
        _ = builder.Property(e => e.CompletedAt);
        _ = builder.Property(e => e.CompletedBy);
        _ = builder.HasIndex(e => new { e.TenantId, e.Number }).IsUnique();
        _ = builder.HasIndex(e => new { e.TenantId, e.Status, e.Type });
        _ = builder.HasIndex(e => new { e.TenantId, e.PlanId });
    }
}
