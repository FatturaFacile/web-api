// <copyright file="FiscalPeriodConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="FiscalPeriod"/> to "fiscal_periods". The periods of a year go with it when the year row is removed.
/// </summary>
public sealed class FiscalPeriodConfiguration : IEntityTypeConfiguration<FiscalPeriod>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<FiscalPeriod> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("fiscal_periods");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(p => p.TenantId);
        _ = builder.Property(p => p.CompanyId);
        _ = builder.Property(p => p.FiscalYearId);
        _ = builder.Property(p => p.PeriodNumber);
        _ = builder.Property(p => p.PeriodName).HasMaxLength(FiscalCalendarRules.PeriodNameMaxLength).IsRequired();
        _ = builder.Property(p => p.StartDate);
        _ = builder.Property(p => p.EndDate);
        _ = builder.Property(p => p.Status).HasMaxLength(30).IsRequired();
        _ = builder.Property(p => p.FiduciaryLockedAt);
        _ = builder.Property(p => p.FiduciaryLockedBy).HasMaxLength(FiscalCalendarRules.PeriodNameMaxLength);
        _ = builder.Property(p => p.FiduciaryLockReason).HasMaxLength(FiscalCalendarRules.TaskNoteMaxLength);
        _ = builder.Ignore(p => p.IsClosed);
        _ = builder.Ignore(p => p.IsFiduciaryLocked);

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(p => p.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<FiscalYear>().WithMany().HasForeignKey(p => p.FiscalYearId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(p => new { p.TenantId, p.FiscalYearId, p.PeriodNumber });
        _ = builder.HasIndex(p => p.CompanyId);
    }
}
