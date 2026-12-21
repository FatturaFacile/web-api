// <copyright file="AssociationCourseInstructorConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations.Associations;

/// <summary>
/// Maps <see cref="AssociationCourseInstructor"/> to the assoc_course_instructors table.
/// </summary>
public sealed class AssociationCourseInstructorConfiguration : IEntityTypeConfiguration<AssociationCourseInstructor>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<AssociationCourseInstructor> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("assoc_course_instructors");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<AssociationCourse>().WithMany().HasForeignKey(e => e.CourseId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<AssociationMember>().WithMany().HasForeignKey(e => e.MemberId).OnDelete(DeleteBehavior.Restrict);
        _ = builder.HasIndex(e => new { e.TenantId, e.MemberId });
        _ = builder.HasIndex(e => e.CourseId);
    }
}
