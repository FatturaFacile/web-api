// <copyright file="FrontierDashboardWorkerDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>A frontier worker of the teleworking dashboard: the teleworking position of the year with the worker.</summary>
public sealed record FrontierDashboardWorkerDto : FrontierTeleworkSummaryDto
{
    /// <summary>Gets the employee.</summary>
    public Guid EmployeeId { get; init; }

    /// <summary>Gets the name of the employee.</summary>
    public string EmployeeName { get; init; } = string.Empty;

    /// <summary>Gets the regime in force.</summary>
    public string Regime { get; init; } = string.Empty;

    /// <summary>Builds the row of a worker.</summary>
    /// <param name="employeeId">The employee.</param>
    /// <param name="employeeName">The name of the employee.</param>
    /// <param name="regime">The regime in force.</param>
    /// <param name="summary">The teleworking position of the year.</param>
    /// <returns>The row.</returns>
    public static FrontierDashboardWorkerDto Of(Guid employeeId, string employeeName, string regime, FrontierTeleworkSummaryDto summary)
    {
        ArgumentNullException.ThrowIfNull(summary);
        return new FrontierDashboardWorkerDto
        {
            EmployeeId = employeeId,
            EmployeeName = employeeName,
            Regime = regime,
            FteRatio = summary.FteRatio,
            ExpectedWorkingDays = summary.ExpectedWorkingDays,
            TotalWorkingDays = summary.TotalWorkingDays,
            RemoteDays = summary.RemoteDays,
            ChDays = summary.ChDays,
            LeaveDays = summary.LeaveDays,
            RemoteRatioPercent = summary.RemoteRatioPercent,
            ProjectedRatioPercent = summary.ProjectedRatioPercent,
            AllowedRemoteDays = summary.AllowedRemoteDays,
            RemainingRemoteDays = summary.RemainingRemoteDays,
            Level = summary.Level,
        };
    }
}
