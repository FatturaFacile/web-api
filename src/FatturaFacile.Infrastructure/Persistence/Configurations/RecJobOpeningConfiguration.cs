// <copyright file="RecJobOpeningConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.HumanResources;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="JobOpening"/> to the rec_job_openings table.</summary>
public sealed class RecJobOpeningConfiguration : IEntityTypeConfiguration<JobOpening>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<JobOpening> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("rec_job_openings");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.Reference).HasMaxLength(40).IsRequired();
        _ = builder.Property(e => e.PositionId);
        _ = builder.Property(e => e.DepartmentId);
        _ = builder.Property(e => e.LocationSite).HasMaxLength(150).IsRequired();
        _ = builder.Property(e => e.EmploymentType).HasMaxLength(40).IsRequired();
        _ = builder.Property(e => e.OpeningsCount);
        _ = builder.Property(e => e.HiresCount);
        _ = builder.Property(e => e.SalaryMin).HasPrecision(14, 2);
        _ = builder.Property(e => e.SalaryMax).HasPrecision(14, 2);
        _ = builder.Property(e => e.SalaryCurrency).HasMaxLength(3);
        _ = builder.Property(e => e.Status).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.PublishedLanguages).IsRequired();
        _ = builder.Property(e => e.Translations).IsRequired();
        _ = builder.Property(e => e.PublishedAt);
        _ = builder.Property(e => e.ClosesAt);
        _ = builder.Property(e => e.ClosedAt);
        _ = builder.HasIndex(e => new { e.TenantId, e.Reference }).IsUnique().HasFilter("deleted_at IS NULL");
        _ = builder.HasIndex(e => new { e.TenantId, e.Status });
        _ = builder.HasIndex(e => e.PositionId);
    }
}
