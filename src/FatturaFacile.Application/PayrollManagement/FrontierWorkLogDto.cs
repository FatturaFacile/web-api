// <copyright file="FrontierWorkLogDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>A day of the work location ledger as returned to clients.</summary>
public sealed record FrontierWorkLogDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the day.</summary>
    public DateOnly WorkDate { get; init; }

    /// <summary>Gets the location: swiss_office, italy_remote, business_travel_ch, business_travel_other or leave_holiday.</summary>
    public string Location { get; init; } = string.Empty;

    /// <summary>Gets the part of the day worked there.</summary>
    public double DayFraction { get; init; }

    /// <summary>Gets how the day was recorded: manual or attendance.</summary>
    public string Source { get; init; } = string.Empty;

    /// <summary>Gets the note.</summary>
    public string? Note { get; init; }
}
