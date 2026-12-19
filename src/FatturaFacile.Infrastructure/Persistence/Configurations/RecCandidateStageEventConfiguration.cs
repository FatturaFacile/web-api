// <copyright file="RecCandidateStageEventConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.HumanResources;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps the history of the stages of a candidate application to the rec_candidate_stage_events table.</summary>
public sealed class RecCandidateStageEventConfiguration : IEntityTypeConfiguration<CandidateStageEvent>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<CandidateStageEvent> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("rec_candidate_stage_events");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.CandidateApplicationId);
        _ = builder.Property(e => e.FromStage).HasMaxLength(30);
        _ = builder.Property(e => e.ToStage).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.ActorUserId);
        _ = builder.Property(e => e.Note);
        _ = builder.HasIndex(e => e.CandidateApplicationId);
    }
}
