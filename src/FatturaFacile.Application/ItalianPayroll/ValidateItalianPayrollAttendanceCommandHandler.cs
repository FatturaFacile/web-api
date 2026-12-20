// <copyright file="ValidateItalianPayrollAttendanceCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Application.Ledger.Closing;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.ItalianPayroll;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ItalianPayroll;

/// <summary>
/// Handles <see cref="ValidateItalianPayrollAttendanceCommand"/>. Errors: an employee without a tax code (the payslips are matched by it) and a
/// time entry that was started and never closed. Warnings: an employee with no linked user, and an employee with no worked time and no leave.
/// The report is kept on the period; the month is marked as validated only when it has no errors.
/// </summary>
/// <param name="periods">The periods.</param>
/// <param name="employees">The employees.</param>
/// <param name="records">The daily time records.</param>
/// <param name="leave">The leave requests.</param>
/// <param name="protector">The protection of the tax codes.</param>
/// <param name="actor">The acting user.</param>
public sealed class ValidateItalianPayrollAttendanceCommandHandler(
    IRepository<ItalianPayrollPeriod> periods,
    IRepository<Employee> employees,
    IRepository<DailyTimeRecord> records,
    IRepository<LeaveRequest> leave,
    ISecretProtector protector,
    ClosingActor actor)
    : IRequestHandler<ValidateItalianPayrollAttendanceCommand, AttendanceValidationReportDto>
{
    private const string Error = "error";
    private const string Warning = "warning";

    private static readonly JsonSerializerOptions ReportOptions = new() { PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower };

    /// <inheritdoc/>
    public Task<AttendanceValidationReportDto> Handle(ValidateItalianPayrollAttendanceCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static void CheckBenefits(IReadOnlyList<FringeBenefitInput> benefits, IReadOnlyList<Employee> staff)
    {
        for (var index = 0; index < benefits.Count; index++)
        {
            var id = benefits[index].EmployeeId!.Value;
            if (!staff.Any(e => e.Id == id))
            {
                var key = ItalianPayrollRules.ItemKey("fringe_benefits", index, "employee_id");
                throw RequestValidationException.ForField(key, $"The selected {ItalianPayrollRules.Label(key)} is invalid.");
            }
        }
    }

    private async Task<AttendanceValidationReportDto> HandleCoreAsync(ValidateItalianPayrollAttendanceCommand request, CancellationToken cancellationToken)
    {
        var period = await periods.GetByIdAsync(request.PeriodId, cancellationToken).ConfigureAwait(false) ?? throw ItalianPayrollErrors.PeriodNotFound();
        ItalianPayrollMonth.Require(period, ItalianPayrollPeriodStatuses.AttendanceOpen, ItalianPayrollPeriodStatuses.Validated);
        var first = ItalianPayrollMonth.First(period);
        var last = ItalianPayrollMonth.Last(period);
        var staff = await ItalianPayrollStaff.EmployedAsync(employees, period, cancellationToken).ConfigureAwait(false);
        var benefits = request.FringeBenefits ?? [];
        CheckBenefits(benefits, staff);
        var userIds = staff.Where(e => e.UserId is not null).Select(e => e.UserId!.Value).ToList();
        var entries = await records.ListAsync(r => userIds.Contains(r.UserId) && r.WorkDate >= first && r.WorkDate <= last, cancellationToken).ConfigureAwait(false);
        var staffIds = staff.Select(e => e.Id).ToList();
        var absences = (await leave.ListAsync(
            l => staffIds.Contains(l.EmployeeId) && l.Status == LeaveRequestStatuses.Approved && l.EndDate >= first && l.StartDate <= last,
            cancellationToken).ConfigureAwait(false)).Select(l => l.EmployeeId).ToHashSet();

        var issues = new List<AttendanceIssueDto>();
        foreach (var employee in staff.OrderBy(e => e.EmployeeNumber, StringComparer.Ordinal))
        {
            Inspect(employee, entries, absences, issues);
        }

        var errors = issues.Count(i => string.Equals(i.Severity, Error, StringComparison.Ordinal));
        var report = new AttendanceValidationReportDto
        {
            Valid = errors == 0,
            Errors = errors,
            Warnings = issues.Count - errors,
            EmployeesChecked = staff.Count,
            WorkedMinutes = entries.Sum(r => r.WorkedMinutes),
            FringeBenefitsTotal = ItalianPayrollAmounts.Text(benefits.Sum(b => b.Amount ?? 0m)),
            FringeBenefits = benefits,
            Issues = issues,
        };
        period.ValidationReportJson = JsonSerializer.Serialize(report, ReportOptions);
        if (report.Valid)
        {
            period.Status = ItalianPayrollPeriodStatuses.Validated;
            period.ValidatedAt = actor.UtcNow;
            period.ValidatedBy = actor.Id;
        }

        periods.Update(period);
        return report;
    }

    private void Inspect(Employee employee, IReadOnlyList<DailyTimeRecord> entries, HashSet<Guid> absences, List<AttendanceIssueDto> issues)
    {
        var name = string.IsNullOrWhiteSpace(employee.FullName) ? employee.EmployeeNumber : employee.FullName;
        if (string.IsNullOrWhiteSpace(employee.ItalianCodiceFiscale) || string.IsNullOrWhiteSpace(protector.Unprotect(employee.ItalianCodiceFiscale)))
        {
            issues.Add(new AttendanceIssueDto(employee.Id, Error, "missing_tax_code", $"{name} has no tax code."));
        }

        if (employee.UserId is not { } userId)
        {
            issues.Add(new AttendanceIssueDto(employee.Id, Warning, "no_linked_user", $"{name} has no linked user, so no attendance can be read."));
            return;
        }

        var own = entries.Where(r => r.UserId == userId).ToList();
        foreach (var entry in own.Where(r => r.StartTime is not null && r.EndTime is null).OrderBy(r => r.WorkDate))
        {
            issues.Add(new AttendanceIssueDto(employee.Id, Error, "open_time_entry", $"{name} has a time entry on {entry.WorkDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)} that was never closed."));
        }

        if (!own.Exists(r => r.WorkedMinutes > 0) && !absences.Contains(employee.Id))
        {
            issues.Add(new AttendanceIssueDto(employee.Id, Warning, "no_attendance", $"{name} has no worked time and no approved leave in the month."));
        }
    }
}
