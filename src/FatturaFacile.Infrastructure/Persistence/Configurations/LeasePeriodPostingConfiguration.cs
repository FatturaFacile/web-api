// <copyright file="LeasePeriodPostingConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.LeaseAccounting;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="LeasePeriodPosting"/> to the Laravel table "lease_period_postings".</summary>
public sealed class LeasePeriodPostingConfiguration : IEntityTypeConfiguration<LeasePeriodPosting>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<LeasePeriodPosting> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("lease_period_postings");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.LeaseContractId);
        _ = builder.Property(e => e.ScheduleLineId);
        _ = builder.Property(e => e.PeriodNumber);
        _ = builder.Property(e => e.PostingDate);
        _ = builder.Property(e => e.JournalEntryId);
        _ = builder.Property(e => e.Interest).HasPrecision(18, 2);
        _ = builder.Property(e => e.Depreciation).HasPrecision(18, 2);
        _ = builder.Property(e => e.Payment).HasPrecision(18, 2);
        _ = builder.HasOne<LeaseContract>().WithMany().HasForeignKey(e => e.LeaseContractId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.TenantId, e.LeaseContractId, e.PeriodNumber }).IsUnique();
        _ = builder.HasIndex(e => new { e.TenantId, e.PostingDate });
    }
}
