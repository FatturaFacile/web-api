// <copyright file="LmHolidayCalendar.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.LeaveManagement;

/// <summary>The holiday calendar of a country, canton or province and year.</summary>
public sealed class LmHolidayCalendar : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the code, unique in the company for a year.</summary>
    public string Code { get; set; } = string.Empty;

    /// <summary>Gets or sets the name.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Gets or sets the country.</summary>
    public string Country { get; set; } = LmCountries.Switzerland;

    /// <summary>Gets or sets the canton or province.</summary>
    public string? CantonOrProvinceCode { get; set; }

    /// <summary>Gets or sets the municipality.</summary>
    public string? MunicipalityName { get; set; }

    /// <summary>Gets or sets the day of the patron saint (MM-DD).</summary>
    public string? MunicipalityPatronSaintDate { get; set; }

    /// <summary>Gets or sets the patron saint.</summary>
    public string? MunicipalityPatronSaintName { get; set; }

    /// <summary>Gets or sets the year.</summary>
    public int Year { get; set; }

    /// <summary>Gets or sets the rule for a holiday on a Sunday.</summary>
    public string SundayHolidayRule { get; set; } = LmSundayHolidayRules.CompensatoryPayOrDay;

    /// <summary>Gets or sets the holidays as a JSON array.</summary>
    public string? HolidaysJson { get; set; }

    /// <summary>Gets or sets the working days as a JSON array (MON..SUN).</summary>
    public string? WorkingDaysJson { get; set; }

    /// <summary>Gets or sets a value indicating whether the calendar is used.</summary>
    public bool IsActive { get; set; } = true;

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
