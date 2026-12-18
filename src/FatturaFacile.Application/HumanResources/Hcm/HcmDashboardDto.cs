// <copyright file="HcmDashboardDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.HumanResources.Hcm;

/// <summary>
/// The dashboard of the human capital: the headcount, what expires within the window, the leave requests that wait for approval
/// and the readiness of a payroll month. It is worked out on request and never cached.
/// </summary>
public sealed record HcmDashboardDto
{
    /// <summary>Gets the day the dashboard is as of, as yyyy-MM-dd.</summary>
    public string AsOf { get; init; } = string.Empty;

    /// <summary>Gets the days of the window of expiries.</summary>
    public int WindowDays { get; init; }

    /// <summary>Gets the headcount.</summary>
    public HcmHeadcountDto Headcount { get; init; } = new();

    /// <summary>Gets what expires within the window.</summary>
    public HcmExpiringDto Expiring { get; init; } = new();

    /// <summary>Gets the leave requests that wait for approval.</summary>
    public HcmPendingLeavesDto PendingLeaveApprovals { get; init; } = new(0, 0, []);

    /// <summary>Gets the readiness of the payroll month.</summary>
    public HcmPayrollReadinessDto PayrollReadiness { get; init; } = new(0, 0, string.Empty, 0, 0, Ready: true);
}
