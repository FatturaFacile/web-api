// <copyright file="ClassroomCohortConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Academy;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="ClassroomCohort"/> to the Laravel table "academy_classroom_cohorts".
/// </summary>
public sealed class ClassroomCohortConfiguration : IEntityTypeConfiguration<ClassroomCohort>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<ClassroomCohort> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("academy_classroom_cohorts");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.TeacherId);
        _ = builder.Property(e => e.Name).HasMaxLength(ClassroomCohort.NameMaxLength).IsRequired();
        _ = builder.Property(e => e.JoinCode).HasMaxLength(ClassroomCohort.JoinCodeMaxLength).IsRequired();
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => e.JoinCode).IsUnique();
        _ = builder.HasIndex(e => new { e.TenantId, e.TeacherId });
    }
}
