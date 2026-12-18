// <copyright file="HrTrainingCourseConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.HumanResources;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="TrainingCourse"/>.</summary>
public sealed class HrTrainingCourseConfiguration : IEntityTypeConfiguration<TrainingCourse>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<TrainingCourse> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("hr_training_courses");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.CourseCode).HasMaxLength(60).IsRequired();
        _ = builder.Property(e => e.Title).HasMaxLength(200).IsRequired();
        _ = builder.Property(e => e.Category).HasMaxLength(60).IsRequired();
        _ = builder.Property(e => e.Provider).HasMaxLength(150).IsRequired();
        _ = builder.Property(e => e.DurationHours).HasPrecision(6, 2);
        _ = builder.Property(e => e.CostPerParticipant).HasPrecision(18, 2);
        _ = builder.Property(e => e.Currency).HasMaxLength(3).IsRequired();
        _ = builder.Property(e => e.ValidityMonths);
        _ = builder.Property(e => e.IsMandatoryCompliance);
        _ = builder.Property(e => e.IsActive);
        _ = builder.HasIndex(e => new { e.TenantId, e.CourseCode }).IsUnique().HasFilter("deleted_at IS NULL");
    }
}
