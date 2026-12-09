// <copyright file="ClassroomAssignmentConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Academy;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="ClassroomAssignment"/> to the Laravel table "academy_classroom_assignments".
/// </summary>
public sealed class ClassroomAssignmentConfiguration : IEntityTypeConfiguration<ClassroomAssignment>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<ClassroomAssignment> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("academy_classroom_assignments");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.CohortId);
        _ = builder.Property(e => e.TrackId);
        _ = builder.Property(e => e.DueDate);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<ClassroomCohort>().WithMany().HasForeignKey(e => e.CohortId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<AcademyLearningTrack>().WithMany().HasForeignKey(e => e.TrackId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.CohortId, e.TrackId }).IsUnique();
        _ = builder.HasIndex(e => new { e.TenantId, e.CohortId });
    }
}
