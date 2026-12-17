// <copyright file="HrPositionConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.HumanResources;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="Position"/> to the hr_positions table.</summary>
public sealed class HrPositionConfiguration : IEntityTypeConfiguration<Position>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<Position> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("hr_positions");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.Code).HasMaxLength(60).IsRequired();
        _ = builder.Property(e => e.Title).HasMaxLength(150).IsRequired();
        _ = builder.Property(e => e.ReadinessLevel).HasMaxLength(30);
        _ = builder.Property(e => e.DepartmentId);
        _ = builder.Property(e => e.JobGradeId);
        _ = builder.Property(e => e.ReportsToPositionId);
        _ = builder.Property(e => e.HeadcountBudget);
        _ = builder.Property(e => e.IsCriticalRole);
        _ = builder.Property(e => e.SuccessorEmployeeId);
        _ = builder.Property(e => e.IsActive);
        _ = builder.HasIndex(e => new { e.TenantId, e.Code }).IsUnique().HasFilter("deleted_at IS NULL");
    }
}
