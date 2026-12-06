// <copyright file="PeriodLockConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="PeriodLock"/> to "period_locks".
/// </summary>
public sealed class PeriodLockConfiguration : IEntityTypeConfiguration<PeriodLock>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<PeriodLock> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("period_locks");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(l => l.TenantId);
        _ = builder.Property(l => l.FiscalPeriodId);
        _ = builder.Property(l => l.SubledgerModule).HasMaxLength(FiscalCalendarRules.PeriodNameMaxLength).IsRequired();
        _ = builder.Property(l => l.IsLocked);
        _ = builder.Property(l => l.LockedBy);
        _ = builder.Property(l => l.LockedAt);

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(l => l.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<FiscalPeriod>().WithMany().HasForeignKey(l => l.FiscalPeriodId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(l => new { l.FiscalPeriodId, l.SubledgerModule });
    }
}
