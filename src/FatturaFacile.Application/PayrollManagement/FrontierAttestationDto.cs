// <copyright file="FrontierAttestationDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>The days in Switzerland, the remote days in Italy and the compliance with the daily return of a worker in a year.</summary>
public sealed record FrontierAttestationDto
{
    /// <summary>Gets the calendar year.</summary>
    public int Year { get; init; }

    /// <summary>Gets the days worked in Switzerland.</summary>
    public double DaysInSwitzerland { get; init; }

    /// <summary>Gets the days teleworked from Italy.</summary>
    public double RemoteDaysItaly { get; init; }

    /// <summary>Gets the days of business travel.</summary>
    public double BusinessTravelDays { get; init; }

    /// <summary>Gets the days of leave and holiday.</summary>
    public double LeaveDays { get; init; }

    /// <summary>Gets the days with a daily return.</summary>
    public double DailyReturnDays { get; init; }

    /// <summary>Gets the nights away from home.</summary>
    public int NightsAway { get; init; }

    /// <summary>Gets a value indicating whether the daily return requirement is met.</summary>
    public bool DailyReturnCompliant { get; init; }

    /// <summary>Gets a value indicating whether the worker returns weekly instead of daily.</summary>
    public bool WeeklyReturn { get; init; }
}
