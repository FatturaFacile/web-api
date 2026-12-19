// <copyright file="LmHolidayCatalogDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.LeaveManagement;

/// <summary>The statutory holidays of a country and year, with the lists to choose a jurisdiction from.</summary>
public sealed record LmHolidayCatalogDto
{
    /// <summary>Gets the country.</summary>
    public string Country { get; init; } = string.Empty;

    /// <summary>Gets the year.</summary>
    public int Year { get; init; }

    /// <summary>Gets the Swiss cantons.</summary>
    public IReadOnlyList<string> Cantons { get; init; } = [];

    /// <summary>Gets the patron saints of the known Italian cities.</summary>
    public IReadOnlyDictionary<string, LmPatronSaintDto> ItalianPatronSaints { get; init; } = new Dictionary<string, LmPatronSaintDto>(StringComparer.Ordinal);

    /// <summary>Gets the holidays.</summary>
    public IReadOnlyList<LmHolidayEntryDto> Holidays { get; init; } = [];
}
