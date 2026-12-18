// <copyright file="ReconciliationExporter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.HumanResources.TimeReports;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using HrEmployeeRecord = FatturaFacile.Domain.HumanResources.Employee;

namespace FatturaFacile.Application.HumanResources.Reconciliation;

/// <summary>
/// Writes the files of a locked payroll month from its snapshot: the Libro Unico del Lavoro extract in CSV, JSON and XML for
/// the Italian employees and the salary declaration structure for the Swiss ones. None of them is certified.
/// </summary>
/// <param name="employees">The personnel records.</param>
/// <param name="profiles">The time profiles.</param>
/// <param name="days">The daily records.</param>
/// <param name="tenants">The companies.</param>
/// <param name="tenant">The current company.</param>
public sealed class ReconciliationExporter(
    IRepository<HrEmployeeRecord> employees,
    IRepository<TimeProfile> profiles,
    IRepository<DailyTimeRecord> days,
    IRepository<Tenant> tenants,
    ITenantProvider tenant)
{
    private const string DayFormat = "yyyy-MM-dd";
    private const string Switzerland = "CH";
    private const string Italy = "IT";
    private const string UnknownUid = "CHE-000.000.000";

    /// <summary>Writes a file.</summary>
    /// <param name="snapshot">The snapshot of the locked month.</param>
    /// <param name="format">The format (see <see cref="ReconciliationFormats"/>).</param>
    /// <param name="jurisdiction">Only the employees of this jurisdiction; Italy for the LUL formats and Switzerland for the declaration when it is null.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The file.</returns>
    public Task<TimeExportFile> ExportAsync(PayrollReconciliation snapshot, string format, string? jurisdiction, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(snapshot);
        return ExportCoreAsync(snapshot, format, jurisdiction, cancellationToken);
    }

    private static TimeExportFile File(string name, string contentType, string content) =>
        new(name, contentType, Encoding.UTF8.GetBytes(content));

    private static string Json(ReconciliationExportFacts facts)
    {
        var document = new Dictionary<string, object?>(StringComparer.Ordinal)
        {
            ["schema"] = "fatturafacile.hr.lul-attendance",
            ["version"] = "1.0",
            ["period"] = new { year = facts.Year, month = facts.Month, from = facts.From, to = facts.To },
            ["company"] = new { name = facts.CompanyName },
            ["reconciliation"] = new { locked_at = facts.LockedAt, blocking_anomalies = facts.BlockingCount, warning_anomalies = facts.WarningCount, overridden = facts.Overridden },
            ["employees"] = facts.Employees.Select(x => new
            {
                employee_id = x.EmployeeId,
                employee_number = x.EmployeeNumber,
                full_name = x.FullName,
                jurisdiction = x.Jurisdiction,
                fte_ratio = x.FteRatio,
                payable_hours = x.Breakdown,
            }).ToList(),
            ["totals"] = facts.Totals,
        };
        return ReconciliationJson.WriteIndented(document);
    }

    private async Task<TimeExportFile> ExportCoreAsync(PayrollReconciliation snapshot, string format, string? jurisdiction, CancellationToken cancellationToken)
    {
        var period = string.Create(CultureInfo.InvariantCulture, $"{snapshot.Year:0000}-{snapshot.Month:00}");
        var wanted = jurisdiction ?? (string.Equals(format, ReconciliationFormats.SwissdecElm, StringComparison.Ordinal) ? Switzerland : Italy);
        var rows = (ReconciliationJson.Read<List<ReconciliationEmployeeDto>>(snapshot.Employees) ?? [])
            .Where(x => string.Equals(wanted, ReconciliationFormats.AllJurisdictions, StringComparison.Ordinal) || string.Equals(x.Jurisdiction, wanted, StringComparison.Ordinal))
            .ToList();
        var facts = await FactsAsync(snapshot, rows, cancellationToken).ConfigureAwait(false);
        return format switch
        {
            ReconciliationFormats.LulCsv => File($"lul_attendance_{period}.csv", "text/csv; charset=UTF-8", await CsvAsync(snapshot, rows, cancellationToken).ConfigureAwait(false)),
            ReconciliationFormats.LulJson => File($"lul_attendance_{period}.json", "application/json", Json(facts)),
            ReconciliationFormats.LulXml => File($"lul_attendance_{period}.xml", "application/xml", ReconciliationXml.LulAttendance(facts)),
            _ => File($"swissdec_elm_attendance_{period}.xml", "application/xml", ReconciliationXml.SwissdecElm(facts)),
        };
    }

    private async Task<string> CsvAsync(PayrollReconciliation snapshot, List<ReconciliationEmployeeDto> rows, CancellationToken cancellationToken)
    {
        var from = new DateOnly(snapshot.Year, snapshot.Month, 1);
        var to = from.AddMonths(1).AddDays(-1);
        var users = rows.Where(x => x.UserId is not null).Select(x => x.UserId!.Value).ToList();
        var records = users.Count == 0
            ? []
            : await days.ListAsync(x => users.Contains(x.UserId) && x.WorkDate >= from && x.WorkDate <= to, cancellationToken).ConfigureAwait(false);
        var order = users.Select((id, index) => (id, index)).ToDictionary(x => x.id, x => x.index);
        var names = rows.Where(x => x.UserId is not null).ToDictionary(x => x.UserId!.Value, x => x.FullName);
        var text = LulCsvBuilder.Build(records.OrderBy(x => order[x.UserId]).ThenBy(x => x.WorkDate), names);
        return users.Count == 0 ? string.Empty : text.TrimEnd('\r', '\n') + "\r\n";
    }

    private async Task<ReconciliationExportFacts> FactsAsync(PayrollReconciliation snapshot, List<ReconciliationEmployeeDto> rows, CancellationToken cancellationToken)
    {
        var company = tenant.TenantId is { } id ? await tenants.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) : null;
        var ids = rows.ConvertAll(x => x.EmployeeId);
        var users = rows.Where(x => x.UserId is not null).Select(x => x.UserId!.Value).ToList();
        Dictionary<Guid, HrEmployeeRecord> records = [];
        Dictionary<Guid, TimeProfile> timeProfiles = [];
        if (ids.Count > 0)
        {
            foreach (var record in await employees.ListAsync(x => ids.Contains(x.Id), cancellationToken).ConfigureAwait(false))
            {
                records[record.Id] = record;
            }
        }

        if (users.Count > 0)
        {
            foreach (var profile in await profiles.ListAsync(x => users.Contains(x.UserId), cancellationToken).ConfigureAwait(false))
            {
                _ = timeProfiles.TryAdd(profile.UserId, profile);
            }
        }

        var details = new Dictionary<Guid, ReconciliationEmployeeDetail>();
        foreach (var row in rows.Where(x => records.ContainsKey(x.EmployeeId)))
        {
            var record = records[row.EmployeeId];
            var weekly = row.UserId is { } user ? timeProfiles.GetValueOrDefault(user)?.WeeklyHours : null;
            details[row.EmployeeId] = new ReconciliationEmployeeDetail(
                record.FirstName,
                record.LastName,
                record.HireDate.ToString(DayFormat, CultureInfo.InvariantCulture),
                record.TerminationDate?.ToString(DayFormat, CultureInfo.InvariantCulture),
                weekly);
        }

        var from = new DateOnly(snapshot.Year, snapshot.Month, 1);
        return new ReconciliationExportFacts(
            snapshot.Year,
            snapshot.Month,
            from.ToString(DayFormat, CultureInfo.InvariantCulture),
            from.AddMonths(1).AddDays(-1).ToString(DayFormat, CultureInfo.InvariantCulture),
            company?.LegalName ?? string.Empty,
            company?.VatNumber ?? UnknownUid,
            (snapshot.LockedAt ?? DateTime.UnixEpoch).ToString("yyyy-MM-ddTHH:mm:ssZ", CultureInfo.InvariantCulture),
            snapshot.BlockingCount,
            snapshot.WarningCount,
            snapshot.OverrideReason is not null,
            rows,
            PayableHoursDto.Sum([.. rows.Select(x => x.Breakdown)]),
            details);
    }
}
