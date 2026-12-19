// <copyright file="HrPerformanceReviewConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.HumanResources;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="PerformanceReview"/> to the hr_performance_reviews table.</summary>
public sealed class HrPerformanceReviewConfiguration : IEntityTypeConfiguration<PerformanceReview>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<PerformanceReview> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("hr_performance_reviews");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.EmployeeId);
        _ = builder.Property(e => e.ReviewerEmployeeId);
        _ = builder.Property(e => e.ReviewNumber).HasMaxLength(60).IsRequired();
        _ = builder.Property(e => e.ReviewPeriod).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.ReviewType).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.ReviewDate);
        _ = builder.Property(e => e.OverallRating).HasPrecision(4, 2);
        _ = builder.Property(e => e.GoalsScore).HasPrecision(4, 2);
        _ = builder.Property(e => e.CompetenciesScore).HasPrecision(4, 2);
        _ = builder.Property(e => e.Status).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.PromotionRecommended);
        _ = builder.Property(e => e.RecommendedJobGradeId);
        _ = builder.Property(e => e.RecommendedSalaryIncreasePercent).HasPrecision(5, 2);
        _ = builder.Property(e => e.CareerPathNotes);
        _ = builder.Property(e => e.SuccessorReadiness).HasMaxLength(30);
        _ = builder.Property(e => e.Goals);
        _ = builder.Property(e => e.Competencies);
        _ = builder.Property(e => e.Strengths);
        _ = builder.Property(e => e.ImprovementAreas);
        _ = builder.Property(e => e.IsLocked);
        _ = builder.Property(e => e.CompletedAt);
        _ = builder.HasIndex(e => new { e.TenantId, e.ReviewNumber }).IsUnique().HasFilter("deleted_at IS NULL");
        _ = builder.HasIndex(e => new { e.TenantId, e.EmployeeId });
    }
}
