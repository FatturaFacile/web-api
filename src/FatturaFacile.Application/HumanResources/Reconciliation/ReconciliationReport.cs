// <copyright file="ReconciliationReport.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.HumanResources.Reconciliation;

/// <summary>The result of the monthly payroll reconciliation: the payable hours per employee and in total, and the anomalies.</summary>
/// <param name="Year">The year.</param>
/// <param name="Month">The month.</param>
/// <param name="From">The first day.</param>
/// <param name="To">The last day.</param>
/// <param name="ClosingStatus">The state of the monthly closing: open, closed or reopened.</param>
/// <param name="ClosingId">The monthly closing, when there is one.</param>
/// <param name="Employees">The employees, with their payable hours.</param>
/// <param name="Totals">The payable hours of the whole company.</param>
/// <param name="Anomalies">The anomalies, blocking first.</param>
public sealed record ReconciliationReport(
    int Year,
    int Month,
    DateOnly From,
    DateOnly To,
    string ClosingStatus,
    Guid? ClosingId,
    IReadOnlyList<ReconciliationEmployeeDto> Employees,
    PayableHoursDto Totals,
    IReadOnlyList<ReconciliationAnomalyDto> Anomalies)
{
    /// <summary>The month has no closing.</summary>
    public const string StatusOpen = "open";

    /// <summary>The month is closed.</summary>
    public const string StatusClosed = "closed";

    /// <summary>The month was closed and opened again.</summary>
    public const string StatusReopened = "reopened";

    /// <summary>Gets the number of blocking anomalies.</summary>
    public int BlockingCount => Anomalies.Count(x => x.IsBlocking);

    /// <summary>Gets the number of warnings.</summary>
    public int WarningCount => Anomalies.Count - BlockingCount;

    /// <summary>Gets a value indicating whether the month is locked.</summary>
    public bool IsLocked => string.Equals(ClosingStatus, StatusClosed, StringComparison.Ordinal);

    /// <summary>Gets a value indicating whether the month can be locked without an override.</summary>
    public bool CanLock => !IsLocked && BlockingCount == 0;

    /// <summary>Gets the headline figures.</summary>
    /// <returns>The summary.</returns>
    public ReconciliationSummaryDto Summary() => new(Employees.Count, BlockingCount, WarningCount, CanLock, IsLocked);

    /// <summary>Takes one page of the anomalies, optionally filtered.</summary>
    /// <param name="severity">Only this severity.</param>
    /// <param name="code">Only this code.</param>
    /// <param name="employeeId">Only this employee.</param>
    /// <param name="page">The page, from 1.</param>
    /// <param name="perPage">The size of a page.</param>
    /// <returns>The anomalies of the page and the paging.</returns>
    public (IReadOnlyList<ReconciliationAnomalyDto> Items, AnomalyPageDto Page) AnomalyPage(string? severity, string? code, Guid? employeeId, int page, int perPage)
    {
        var matching = Anomalies.Where(x => Matches(x, severity, code, employeeId)).ToList();
        var size = Math.Max(1, perPage);
        var current = Math.Max(1, page);
        var last = Math.Max(1, (int)Math.Ceiling(matching.Count / (double)size));
        return ([.. matching.Skip((current - 1) * size).Take(size)], new AnomalyPageDto(current, size, matching.Count, last));
    }

    private static bool Matches(ReconciliationAnomalyDto anomaly, string? severity, string? code, Guid? employeeId)
    {
        var sameSeverity = severity is null || string.Equals(anomaly.Severity, severity, StringComparison.Ordinal);
        var sameCode = code is null || string.Equals(anomaly.Code, code, StringComparison.Ordinal);
        return sameSeverity && sameCode && (employeeId is null || anomaly.EmployeeId == employeeId);
    }
}
