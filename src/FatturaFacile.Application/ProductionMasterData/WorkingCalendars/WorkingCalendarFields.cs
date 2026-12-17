// <copyright file="WorkingCalendarFields.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ProductionMasterData.WorkingCalendars;

/// <summary>The fields of a calendar form; shifts and closures, when sent, replace the existing ones.</summary>
public abstract record WorkingCalendarFields
{
    /// <summary>Gets the code.</summary>
    public Optional<string?> Code { get; init; }

    /// <summary>Gets the name.</summary>
    public Optional<string?> Name { get; init; }

    /// <summary>Gets the time zone.</summary>
    public Optional<string?> Timezone { get; init; }

    /// <summary>Gets the country.</summary>
    public Optional<string?> CountryCode { get; init; }

    /// <summary>Gets the canton or province.</summary>
    public Optional<string?> RegionCode { get; init; }

    /// <summary>Gets the HR holiday calendar, not available yet.</summary>
    public Optional<Guid?> InheritHolidayCalendarId { get; init; }

    /// <summary>Gets whether it is the default calendar.</summary>
    public Optional<bool?> IsDefault { get; init; }

    /// <summary>Gets the shifts.</summary>
    public Optional<IReadOnlyList<CalendarShiftInput>?> Shifts { get; init; }

    /// <summary>Gets the shutdowns.</summary>
    public Optional<IReadOnlyList<CalendarClosureInput>?> Closures { get; init; }
}
