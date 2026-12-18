// <copyright file="HrTrainingRecordConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.HumanResources;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="TrainingRecord"/>.</summary>
public sealed class HrTrainingRecordConfiguration : IEntityTypeConfiguration<TrainingRecord>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<TrainingRecord> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("hr_training_records");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.EmployeeId);
        _ = builder.Property(e => e.CourseId);
        _ = builder.Property(e => e.EnrollmentNumber).HasMaxLength(60).IsRequired();
        _ = builder.Property(e => e.Status).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.AssignedDate);
        _ = builder.Property(e => e.ScheduledDate);
        _ = builder.Property(e => e.CompletedDate);
        _ = builder.Property(e => e.Score).HasPrecision(5, 2);
        _ = builder.Property(e => e.CostAmount).HasPrecision(18, 2);
        _ = builder.Property(e => e.Currency).HasMaxLength(3).IsRequired();
        _ = builder.Property(e => e.IsLocked);
        _ = builder.Property(e => e.CertificateIssued);
        _ = builder.Property(e => e.Notes);
        _ = builder.HasIndex(e => new { e.TenantId, e.EnrollmentNumber }).IsUnique().HasFilter("deleted_at IS NULL");
        _ = builder.HasIndex(e => new { e.TenantId, e.EmployeeId });
    }
}
