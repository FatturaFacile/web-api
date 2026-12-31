// <copyright file="FiscalCalendar.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Ledger;

/// <summary>
/// The rule that cuts the fiscal years of a company and ledger into periods (table "fiscal_calendars"). A calendar without tenant is
/// a template that every tenant may copy.
/// </summary>
public sealed class FiscalCalendar : BaseEnterpriseEntity, IGlobalRecordEntity, ICompanyEntity
{
    /// <summary>
    /// The longest code.
    /// </summary>
    public const int CodeMaxLength = 40;

    /// <summary>
    /// The longest name.
    /// </summary>
    public const int NameMaxLength = 100;

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <inheritdoc/>
    public Guid? CompanyId { get; private set; }

    /// <summary>
    /// Gets or sets the code, unique among the calendars of a tenant.
    /// </summary>
    public string Code { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the name.
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the ledger, as "statutory".
    /// </summary>
    public string LedgerType { get; set; } = JournalTypes.StatutoryLedger;

    /// <summary>
    /// Gets or sets the shape, see <see cref="FiscalCalendarTypes"/>.
    /// </summary>
    public string CalendarType { get; set; } = FiscalCalendarTypes.CalendarYear;

    /// <summary>
    /// Gets or sets the month (1 to 12) in which a fiscal year starts.
    /// </summary>
    public int StartMonth { get; set; } = 1;

    /// <summary>
    /// Gets or sets the weekday that ends the periods of a week-based calendar.
    /// </summary>
    public DayOfWeek WeekEndDay { get; set; } = DayOfWeek.Saturday;

    /// <summary>
    /// Gets or sets a value indicating whether a week-based year ends on the last such weekday of its month (otherwise on the one
    /// nearest to the month end).
    /// </summary>
    public bool EndsOnLastWeekdayOfMonth { get; set; } = true;

    /// <summary>
    /// Gets or sets a value indicating whether a year has an adjustment period after the twelve regular ones.
    /// </summary>
    public bool HasSpecialPeriod { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <inheritdoc/>
    public void AssignCompany(Guid? companyId) => CompanyId = companyId;
}
