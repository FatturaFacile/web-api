// <copyright file="FrontierTeleworkSummaryDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>The teleworking position of a worker in a year.</summary>
public record FrontierTeleworkSummaryDto
{
    /// <summary>Gets the part-time percentage as a ratio.</summary>
    public double FteRatio { get; init; }

    /// <summary>Gets the working days expected in the year.</summary>
    public double ExpectedWorkingDays { get; init; }

    /// <summary>Gets the effective working days logged.</summary>
    public double TotalWorkingDays { get; init; }

    /// <summary>Gets the days teleworked from Italy.</summary>
    public double RemoteDays { get; init; }

    /// <summary>Gets the days worked in Switzerland.</summary>
    public double ChDays { get; init; }

    /// <summary>Gets the days of leave.</summary>
    public double LeaveDays { get; init; }

    /// <summary>Gets the remote days over the days logged, in percent.</summary>
    public double RemoteRatioPercent { get; init; }

    /// <summary>Gets the remote days over the whole year, in percent: the figure the threshold applies to.</summary>
    public double ProjectedRatioPercent { get; init; }

    /// <summary>Gets the remote days the threshold allows.</summary>
    public double AllowedRemoteDays { get; init; }

    /// <summary>Gets the remote days left before the threshold.</summary>
    public double RemainingRemoteDays { get; init; }

    /// <summary>Gets the level: ok, warning, critical or breach.</summary>
    public string Level { get; init; } = FrontierTeleworkLevels.Ok;
}
