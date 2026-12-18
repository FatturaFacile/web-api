// <copyright file="HrLeaveAccrualPostingConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.HumanResources;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="LeaveAccrualPosting"/> to the hr_leave_accrual_postings table.</summary>
public sealed class HrLeaveAccrualPostingConfiguration : IEntityTypeConfiguration<LeaveAccrualPosting>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<LeaveAccrualPosting> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("hr_leave_accrual_postings");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.LeaveBalanceId);
        _ = builder.Property(e => e.AccrualPolicyId);
        _ = builder.Property(e => e.Period).HasMaxLength(7).IsRequired();
        _ = builder.Property(e => e.Hours).HasPrecision(8, 2);
        _ = builder.HasIndex(e => new { e.LeaveBalanceId, e.Period }).IsUnique();
        _ = builder.HasIndex(e => new { e.TenantId, e.Period });
    }
}
