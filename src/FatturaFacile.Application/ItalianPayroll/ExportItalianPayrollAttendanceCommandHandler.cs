// <copyright file="ExportItalianPayrollAttendanceCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using FatturaFacile.Application.HumanResources.TimeReports;
using FatturaFacile.Application.Ledger.Closing;
using FatturaFacile.Application.Ledger.Export;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.ItalianPayroll;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ItalianPayroll;

/// <summary>
/// Handles <see cref="ExportItalianPayrollAttendanceCommand"/>: writes one line per worked day (causal "ORD") and per weekday of approved leave
/// (vacation, sickness, accident and maternity), with the causal code of the consultant from the saved mappings (the internal code when a
/// causal is not mapped), and moves the period to "exported_to_cdl". The same layout is used for every consultant format; only the codes differ.
/// </summary>
/// <param name="periods">The periods.</param>
/// <param name="employees">The employees.</param>
/// <param name="records">The daily time records.</param>
/// <param name="leave">The leave requests.</param>
/// <param name="leaveTypes">The leave types.</param>
/// <param name="mappings">The causal mappings.</param>
/// <param name="actor">The acting user.</param>
public sealed class ExportItalianPayrollAttendanceCommandHandler(
    IRepository<ItalianPayrollPeriod> periods,
    IRepository<Employee> employees,
    IRepository<DailyTimeRecord> records,
    IRepository<LeaveRequest> leave,
    IRepository<LeaveType> leaveTypes,
    IRepository<ItalianPayrollCausalMapping> mappings,
    ClosingActor actor)
    : IRequestHandler<ExportItalianPayrollAttendanceCommand, LedgerExportFile>
{
    private const string Ordinary = "ORD";
    private const string Header = "AZIENDA;MATRICOLA;COGNOME_NOME;DATA;CAUSALE;ORE";
    private const decimal DefaultLeaveHours = 8m;

    /// <inheritdoc/>
    public Task<LedgerExportFile> Handle(ExportItalianPayrollAttendanceCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static string? CausalOf(string category) => category switch
    {
        "vacation" => "FER",
        "sick" => "MAL",
        "accident" => "INF",
        "maternity" => "MAT",
        _ => null,
    };

    private static string Hours(decimal value) => decimal.Round(value, 2, MidpointRounding.AwayFromZero).ToString("0.00", CultureInfo.InvariantCulture).Replace('.', ',');

    private static IEnumerable<(DateOnly Date, string Causal, decimal Hours)> LeaveRows(LeaveRequest absence, Dictionary<Guid, LeaveType> types, DateOnly first, DateOnly last)
    {
        var causal = types.TryGetValue(absence.LeaveTypeId, out var type) ? CausalOf(type.Category) : null;
        if (causal is null)
        {
            yield break;
        }

        var hours = absence.TotalDays > 0m ? absence.TotalHours / absence.TotalDays : DefaultLeaveHours;
        var from = absence.StartDate > first ? absence.StartDate : first;
        var to = absence.EndDate < last ? absence.EndDate : last;
        for (var day = from; day <= to; day = day.AddDays(1))
        {
            if (day.DayOfWeek is not (DayOfWeek.Saturday or DayOfWeek.Sunday))
            {
                yield return (day, causal, hours);
            }
        }
    }

    private async Task<LedgerExportFile> HandleCoreAsync(ExportItalianPayrollAttendanceCommand request, CancellationToken cancellationToken)
    {
        var period = await periods.GetByIdAsync(request.PeriodId, cancellationToken).ConfigureAwait(false) ?? throw ItalianPayrollErrors.PeriodNotFound();
        ItalianPayrollMonth.Require(period, ItalianPayrollPeriodStatuses.Validated, ItalianPayrollPeriodStatuses.ExportedToCdl);
        var format = request.ConsultantFormat!;
        var first = ItalianPayrollMonth.First(period);
        var last = ItalianPayrollMonth.Last(period);
        var staff = await ItalianPayrollStaff.EmployedAsync(employees, period, cancellationToken).ConfigureAwait(false);
        var codes = (await mappings.ListAsync(m => m.ConsultantFormat == format, cancellationToken).ConfigureAwait(false))
            .ToDictionary(m => m.CausalCode, m => m.ExternalCode, StringComparer.Ordinal);
        var userIds = staff.Where(e => e.UserId is not null).Select(e => e.UserId!.Value).ToList();
        var entries = await records.ListAsync(r => userIds.Contains(r.UserId) && r.WorkDate >= first && r.WorkDate <= last && r.WorkedMinutes > 0, cancellationToken).ConfigureAwait(false);
        var staffIds = staff.Select(e => e.Id).ToList();
        var absences = await leave.ListAsync(
            l => staffIds.Contains(l.EmployeeId) && l.Status == LeaveRequestStatuses.Approved && l.EndDate >= first && l.StartDate <= last,
            cancellationToken).ConfigureAwait(false);
        var types = (await leaveTypes.ListAsync(cancellationToken: cancellationToken).ConfigureAwait(false)).ToDictionary(t => t.Id);

        var lines = new List<string> { Header };
        foreach (var employee in staff)
        {
            var rows = new List<(DateOnly Date, string Causal, decimal Hours)>();
            if (employee.UserId is { } userId)
            {
                rows.AddRange(entries.Where(r => r.UserId == userId).Select(r => (r.WorkDate, Ordinary, r.WorkedMinutes / 60m)));
            }

            foreach (var absence in absences.Where(a => a.EmployeeId == employee.Id))
            {
                rows.AddRange(LeaveRows(absence, types, first, last));
            }

            var name = string.IsNullOrWhiteSpace(employee.FullName) ? employee.EmployeeNumber : employee.FullName;
            lines.AddRange(rows.OrderBy(r => r.Date).ThenBy(r => r.Causal, StringComparer.Ordinal).Select(r => string.Join(
                ';',
                request.CompanyCode,
                CsvText.Escape(employee.EmployeeNumber),
                CsvText.Escape(name),
                r.Date.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture),
                CsvText.Escape(codes.GetValueOrDefault(r.Causal, r.Causal)),
                Hours(r.Hours))));
        }

        var content = Encoding.UTF8.GetBytes(CsvText.Join(lines));
        period.Status = ItalianPayrollPeriodStatuses.ExportedToCdl;
        period.ExportFormat = format;
        period.ExportChecksum = Convert.ToHexStringLower(SHA256.HashData(content));
        period.ExportedAt = actor.UtcNow;
        period.ExportedBy = actor.Id;
        periods.Update(period);
        var fileName = string.Create(CultureInfo.InvariantCulture, $"attendance-{format}-{period.Year:0000}-{period.Month:00}.csv");
        return new LedgerExportFile(content, "text/csv", fileName);
    }
}
