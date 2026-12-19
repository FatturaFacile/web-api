// <copyright file="RecInterviewScorecardConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.HumanResources;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps the interview scorecards to the rec_interview_scorecards table.</summary>
public sealed class RecInterviewScorecardConfiguration : IEntityTypeConfiguration<InterviewScorecard>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<InterviewScorecard> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("rec_interview_scorecards");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.CandidateApplicationId);
        _ = builder.Property(e => e.InterviewerUserId);
        _ = builder.Property(e => e.InterviewerName).HasMaxLength(255);
        _ = builder.Property(e => e.Stage).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.CriteriaScores).IsRequired();
        _ = builder.Property(e => e.OverallScore).HasPrecision(4, 2);
        _ = builder.Property(e => e.Recommendation).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.Notes);
        _ = builder.Property(e => e.InterviewedAt);
        _ = builder.HasIndex(e => new { e.CandidateApplicationId, e.InterviewerUserId, e.Stage }).IsUnique().HasFilter("deleted_at IS NULL");
    }
}
