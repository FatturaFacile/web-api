// <copyright file="SaveHolidayCalendarCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.LeaveManagement;

/// <summary>
/// Creates a holiday calendar, or replaces the one with the given identifier. A new calendar without holidays gets the statutory
/// holidays of its jurisdiction; on a replacement the holidays, working days, Sunday rule and flag that are not sent keep their value.
/// </summary>
public sealed record SaveHolidayCalendarCommand : ICommand<LmHolidayCalendarDto>, ITransactionalRequest
{
    /// <summary>Gets the calendar to replace, or null to create one.</summary>
    public Guid? Id { get; init; }

    /// <summary>Gets the code.</summary>
    public string? Code { get; init; }

    /// <summary>Gets the name.</summary>
    public string? Name { get; init; }

    /// <summary>Gets the country.</summary>
    public string? Country { get; init; }

    /// <summary>Gets the canton or province.</summary>
    public string? CantonOrProvinceCode { get; init; }

    /// <summary>Gets the municipality.</summary>
    public string? MunicipalityName { get; init; }

    /// <summary>Gets the day of the patron saint (MM-DD).</summary>
    public string? MunicipalityPatronSaintDate { get; init; }

    /// <summary>Gets the patron saint.</summary>
    public string? MunicipalityPatronSaintName { get; init; }

    /// <summary>Gets the year.</summary>
    public int? Year { get; init; }

    /// <summary>Gets the rule for a holiday on a Sunday.</summary>
    public string? SundayHolidayRule { get; init; }

    /// <summary>Gets the holidays as a JSON array.</summary>
    public string? HolidaysJson { get; init; }

    /// <summary>Gets the working days (MON..SUN).</summary>
    public IReadOnlyList<string>? WorkingDays { get; init; }

    /// <summary>Gets a value indicating whether the calendar is used.</summary>
    public bool? IsActive { get; init; }
}
