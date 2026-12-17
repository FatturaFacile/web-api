// <copyright file="PrjPhaseConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ProjectManagement;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="PrjPhase"/>.</summary>
public sealed class PrjPhaseConfiguration : IEntityTypeConfiguration<PrjPhase>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<PrjPhase> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("prj_phases");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.CompanyId);
        _ = builder.Property(e => e.ProjectId);
        _ = builder.Property(e => e.Name).HasMaxLength(150).IsRequired();
        _ = builder.Property(e => e.SequenceOrder);
        _ = builder.Property(e => e.Status).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.PlannedStartDate);
        _ = builder.Property(e => e.PlannedEndDate);
        _ = builder.HasIndex(e => new { e.TenantId, e.ProjectId });
    }
}
