// <copyright file="HrJobApplicationConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.HumanResources;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="JobApplication"/> to the hr_job_applications table.</summary>
public sealed class HrJobApplicationConfiguration : IEntityTypeConfiguration<JobApplication>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<JobApplication> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("hr_job_applications");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.JobPostingId);
        _ = builder.Property(e => e.PipelineStageId);
        _ = builder.Property(e => e.FirstName).IsRequired();
        _ = builder.Property(e => e.LastName).IsRequired();
        _ = builder.Property(e => e.Email).IsRequired();
        _ = builder.Property(e => e.Phone);
        _ = builder.Property(e => e.CoverNote);
        _ = builder.Property(e => e.Source).HasMaxLength(60);
        _ = builder.Property(e => e.Status).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.ConsentUntil);
        _ = builder.Property(e => e.RetentionUntil);
        _ = builder.Property(e => e.DecidedAt);
        _ = builder.Property(e => e.EmployeeId);
        _ = builder.HasIndex(e => new { e.TenantId, e.JobPostingId, e.Status });
        _ = builder.HasIndex(e => new { e.TenantId, e.RetentionUntil });
    }
}
