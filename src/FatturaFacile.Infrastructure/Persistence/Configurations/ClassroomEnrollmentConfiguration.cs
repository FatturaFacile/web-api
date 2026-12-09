// <copyright file="ClassroomEnrollmentConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Academy;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="ClassroomEnrollment"/> to the Laravel table "academy_classroom_enrollments".
/// </summary>
public sealed class ClassroomEnrollmentConfiguration : IEntityTypeConfiguration<ClassroomEnrollment>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<ClassroomEnrollment> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("academy_classroom_enrollments");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.CohortId);
        _ = builder.Property(e => e.UserId);
        _ = builder.Property(e => e.EnrolledAt);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<ClassroomCohort>().WithMany().HasForeignKey(e => e.CohortId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.CohortId, e.UserId }).IsUnique();
        _ = builder.HasIndex(e => new { e.TenantId, e.CohortId });
    }
}
