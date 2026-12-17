// <copyright file="HrWorkPermitProfileConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.HumanResources;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="WorkPermitProfile"/>.</summary>
public sealed class HrWorkPermitProfileConfiguration : IEntityTypeConfiguration<WorkPermitProfile>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<WorkPermitProfile> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("hr_work_permit_profiles");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.EmployeeId);
        _ = builder.Property(e => e.PermitType).HasMaxLength(48).IsRequired();
        _ = builder.Property(e => e.PermitNumber);
        _ = builder.Property(e => e.IssuingCanton).HasMaxLength(4);
        _ = builder.Property(e => e.IssueDate);
        _ = builder.Property(e => e.PermitExpiryDate);
        _ = builder.Property(e => e.RenewalSubmittedAt);
        _ = builder.Property(e => e.CrossBorderRegime).HasMaxLength(48).IsRequired();
        _ = builder.Property(e => e.FirstCrossBorderEmploymentDate);
        _ = builder.Property(e => e.WeeklyReturnConfirmed);
        _ = builder.Property(e => e.WeeklyReturnLastVerifiedAt);
        _ = builder.Property(e => e.RemoteWorkDaysCapPercent).HasPrecision(5, 2);
        _ = builder.Property(e => e.AnnualWorkingDaysBaseline);
        _ = builder.Property(e => e.RemoteWorkDaysUsedYtd).HasPrecision(5, 1);
        _ = builder.HasIndex(e => new { e.TenantId, e.EmployeeId }).IsUnique().HasFilter("deleted_at IS NULL");
        _ = builder.HasIndex(e => new { e.TenantId, e.PermitExpiryDate });
    }
}
