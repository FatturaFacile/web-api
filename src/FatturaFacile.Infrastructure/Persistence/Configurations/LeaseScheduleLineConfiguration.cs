// <copyright file="LeaseScheduleLineConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.LeaseAccounting;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="LeaseScheduleLine"/> to the Laravel table "lease_schedule_lines".</summary>
public sealed class LeaseScheduleLineConfiguration : IEntityTypeConfiguration<LeaseScheduleLine>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<LeaseScheduleLine> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("lease_schedule_lines");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.LeaseContractId);
        _ = builder.Property(e => e.ScheduleVersionId);
        _ = builder.Property(e => e.PeriodNumber);
        _ = builder.Property(e => e.PeriodStart);
        _ = builder.Property(e => e.PeriodEnd);
        _ = builder.Property(e => e.OpeningLiability).HasPrecision(18, 2);
        _ = builder.Property(e => e.Payment).HasPrecision(18, 2);
        _ = builder.Property(e => e.Interest).HasPrecision(18, 2);
        _ = builder.Property(e => e.Principal).HasPrecision(18, 2);
        _ = builder.Property(e => e.ClosingLiability).HasPrecision(18, 2);
        _ = builder.Property(e => e.RouOpening).HasPrecision(18, 2);
        _ = builder.Property(e => e.Depreciation).HasPrecision(18, 2);
        _ = builder.Property(e => e.RouClosing).HasPrecision(18, 2);
        _ = builder.Property(e => e.Status).HasMaxLength(15).IsRequired();
        _ = builder.HasOne<LeaseScheduleVersion>().WithMany().HasForeignKey(e => e.ScheduleVersionId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.TenantId, e.LeaseContractId, e.PeriodNumber });
        _ = builder.HasIndex(e => new { e.TenantId, e.ScheduleVersionId });
    }
}
