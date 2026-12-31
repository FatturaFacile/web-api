// <copyright file="FiscalCalendarConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Table "fiscal_calendars".
/// </summary>
public sealed class FiscalCalendarConfiguration : IEntityTypeConfiguration<FiscalCalendar>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<FiscalCalendar> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("fiscal_calendars");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(c => c.TenantId);
        _ = builder.Property(c => c.CompanyId);
        _ = builder.Property(c => c.Code).HasMaxLength(FiscalCalendar.CodeMaxLength).IsRequired();
        _ = builder.Property(c => c.Name).HasMaxLength(FiscalCalendar.NameMaxLength).IsRequired();
        _ = builder.Property(c => c.LedgerType).HasMaxLength(JournalTypes.ClassifierMaxLength).IsRequired();
        _ = builder.Property(c => c.CalendarType).HasMaxLength(JournalTypes.ClassifierMaxLength).IsRequired();
        _ = builder.Property(c => c.StartMonth);
        _ = builder.Property(c => c.WeekEndDay);
        _ = builder.Property(c => c.EndsOnLastWeekdayOfMonth);
        _ = builder.Property(c => c.HasSpecialPeriod);

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(c => c.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(c => new { c.TenantId, c.Code }).IsUnique().HasFilter("deleted_at IS NULL");
    }
}
