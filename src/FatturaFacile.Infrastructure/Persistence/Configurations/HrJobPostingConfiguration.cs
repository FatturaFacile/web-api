// <copyright file="HrJobPostingConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.HumanResources;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="JobPosting"/> to the hr_job_postings table.</summary>
public sealed class HrJobPostingConfiguration : IEntityTypeConfiguration<JobPosting>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<JobPosting> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("hr_job_postings");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.Title).HasMaxLength(180).IsRequired();
        _ = builder.Property(e => e.Description);
        _ = builder.Property(e => e.DepartmentId);
        _ = builder.Property(e => e.PositionId);
        _ = builder.Property(e => e.Location).HasMaxLength(120);
        _ = builder.Property(e => e.EmploymentType).HasMaxLength(40).IsRequired();
        _ = builder.Property(e => e.Status).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.OpensOn);
        _ = builder.Property(e => e.ClosesOn);
        _ = builder.HasIndex(e => new { e.TenantId, e.Status });
    }
}
