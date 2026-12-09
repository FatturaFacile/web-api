// <copyright file="DailyCourseCheckConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.AdventureParks;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Infrastructure.Persistence.Conventions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="DailyCourseCheck"/> to the Laravel table "adv_daily_course_checks".
/// </summary>
public sealed class DailyCourseCheckConfiguration : IEntityTypeConfiguration<DailyCourseCheck>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<DailyCourseCheck> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("adv_daily_course_checks");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.CheckDate);
        _ = builder.Property(e => e.CheckedByName).HasMaxLength(DailyCourseCheck.CheckedByNameMaxLength).IsRequired();
        _ = builder.Property(e => e.Items).HasSnakeCaseJsonConversion().IsRequired();
        _ = builder.Property(e => e.Outcome).HasMaxLength(InspectionOutcomes.MaxLength).IsRequired();
        _ = builder.Property(e => e.Signature);
        _ = builder.Property(e => e.Notes);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.TenantId, e.CheckDate });
    }
}
