// <copyright file="FiscalYearConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="FiscalYear"/> to "fiscal_years". As in Laravel the year code is not unique in the database.
/// </summary>
public sealed class FiscalYearConfiguration : IEntityTypeConfiguration<FiscalYear>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<FiscalYear> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("fiscal_years");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(y => y.TenantId);
        _ = builder.Property(y => y.CompanyId);
        _ = builder.Property(y => y.LedgerType).HasMaxLength(JournalTypes.ClassifierMaxLength).HasDefaultValue(JournalTypes.StatutoryLedger).IsRequired();
        _ = builder.Property(y => y.CalendarId);
        _ = builder.Property(y => y.YearCode).HasMaxLength(FiscalCalendarRules.YearCodeMaxLength).IsRequired();
        _ = builder.Property(y => y.StartDate);
        _ = builder.Property(y => y.EndDate);
        _ = builder.Property(y => y.Status).HasMaxLength(30).IsRequired();
        _ = builder.Property(y => y.IsLocked);
        _ = builder.Property(y => y.ClosedAt);
        _ = builder.Property(y => y.ClosedBy);
        _ = builder.Property(y => y.ReopenedAt);
        _ = builder.Property(y => y.ReopenedBy);
        _ = builder.Property(y => y.ReopenReason).HasMaxLength(FiscalCalendarRules.ReopenReasonMaxLength);
        _ = builder.Property(y => y.AgmApprovedAt);
        _ = builder.Property(y => y.AgmApprovedBy);
        _ = builder.Property(y => y.AgmResolutionReference).HasMaxLength(FiscalCalendarRules.ResolutionReferenceMaxLength);
        _ = builder.Ignore(y => y.IsClosed);
        _ = builder.Ignore(y => y.IsApprovedAtAgm);
        _ = builder.Ignore(y => y.IsCalendarYear);

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(y => y.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(y => new { y.TenantId, y.YearCode });
        _ = builder.HasIndex(y => y.CompanyId);
    }
}
