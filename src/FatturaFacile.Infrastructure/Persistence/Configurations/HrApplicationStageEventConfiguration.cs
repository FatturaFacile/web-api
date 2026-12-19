// <copyright file="HrApplicationStageEventConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.HumanResources;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="ApplicationStageEvent"/> to the hr_application_stage_events table.</summary>
public sealed class HrApplicationStageEventConfiguration : IEntityTypeConfiguration<ApplicationStageEvent>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<ApplicationStageEvent> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("hr_application_stage_events");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.JobApplicationId);
        _ = builder.Property(e => e.PipelineStageId);
        _ = builder.Property(e => e.ActorId);
        _ = builder.Property(e => e.OccurredAt);
        _ = builder.HasIndex(e => new { e.TenantId, e.JobApplicationId });
    }
}
