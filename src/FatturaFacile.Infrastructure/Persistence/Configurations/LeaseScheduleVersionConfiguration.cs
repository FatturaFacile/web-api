// <copyright file="LeaseScheduleVersionConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.LeaseAccounting;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="LeaseScheduleVersion"/> to the Laravel table "lease_schedule_versions".</summary>
public sealed class LeaseScheduleVersionConfiguration : IEntityTypeConfiguration<LeaseScheduleVersion>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<LeaseScheduleVersion> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("lease_schedule_versions");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.LeaseContractId);
        _ = builder.Property(e => e.VersionNumber);
        _ = builder.Property(e => e.Reason).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.EffectiveDate);
        _ = builder.Property(e => e.StartPeriodNumber);
        _ = builder.Property(e => e.EndPeriodNumber);
        _ = builder.Property(e => e.DiscountRatePercent).HasPrecision(9, 6);
        _ = builder.Property(e => e.PaymentAmount).HasPrecision(18, 2);
        _ = builder.Property(e => e.LiabilityBefore).HasPrecision(18, 2);
        _ = builder.Property(e => e.LiabilityAfter).HasPrecision(18, 2);
        _ = builder.Property(e => e.RouBefore).HasPrecision(18, 2);
        _ = builder.Property(e => e.RouAfter).HasPrecision(18, 2);
        _ = builder.Property(e => e.LiabilityAdjustment).HasPrecision(18, 2);
        _ = builder.Property(e => e.RouAdjustment).HasPrecision(18, 2);
        _ = builder.Property(e => e.ResultAmount).HasPrecision(18, 2);
        _ = builder.Property(e => e.TotalUndiscounted).HasPrecision(18, 2);
        _ = builder.Property(e => e.JournalEntryId);
        _ = builder.Property(e => e.Status).HasMaxLength(15).IsRequired();
        _ = builder.Property(e => e.Notes).HasMaxLength(4000);
        _ = builder.HasOne<LeaseContract>().WithMany().HasForeignKey(e => e.LeaseContractId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.TenantId, e.LeaseContractId, e.VersionNumber }).IsUnique();
    }
}
