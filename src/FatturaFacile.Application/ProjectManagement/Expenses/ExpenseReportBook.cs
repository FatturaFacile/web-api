// <copyright file="ExpenseReportBook.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.ProjectManagement.Timesheets;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.ProjectManagement;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.ProjectManagement.Expenses;

/// <summary>Reads expense reports with their lines.</summary>
/// <param name="reports">The reports.</param>
/// <param name="items">The lines.</param>
/// <param name="staff">The people.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ExpenseReportBook(IRepository<PrjExpenseReport> reports, IRepository<PrjExpenseItem> items, TimesheetStaff staff, IMapper mapper)
{
    /// <summary>Finds a report to change.</summary>
    /// <param name="id">The report.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The report, tracked for change.</returns>
    /// <exception cref="EntityNotFoundException">There is no such report.</exception>
    public async Task<PrjExpenseReport> RequireAsync(Guid id, CancellationToken cancellationToken) =>
        await reports.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw ExpenseErrors.ReportNotFound();

    /// <summary>Reads the lines of a report, by day.</summary>
    /// <param name="reportId">The report.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The lines.</returns>
    public async Task<IReadOnlyList<PrjExpenseItem>> ItemsAsync(Guid reportId, CancellationToken cancellationToken) =>
        [.. (await items.ListAsync(i => i.ExpenseReportId == reportId, cancellationToken).ConfigureAwait(false)).OrderBy(i => i.ExpenseDate).ThenBy(i => i.Id)];

    /// <summary>Describes a report.</summary>
    /// <param name="report">The report.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The report with its lines.</returns>
    public Task<ExpenseReportDto> DescribeAsync(PrjExpenseReport report, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(report);
        return DescribeOneAsync(report, cancellationToken);
    }

    /// <summary>Describes reports, reading their lines and employees once.</summary>
    /// <param name="found">The reports.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The reports with their lines, in the order given.</returns>
    public Task<IReadOnlyList<ExpenseReportDto>> DescribeManyAsync(IReadOnlyList<PrjExpenseReport> found, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(found);
        return DescribeAllAsync(found, cancellationToken);
    }

    private async Task<ExpenseReportDto> DescribeOneAsync(PrjExpenseReport report, CancellationToken cancellationToken) =>
        (await DescribeAllAsync([report], cancellationToken).ConfigureAwait(false))[0];

    private async Task<IReadOnlyList<ExpenseReportDto>> DescribeAllAsync(IReadOnlyList<PrjExpenseReport> found, CancellationToken cancellationToken)
    {
        var ids = found.Select(r => r.Id).ToList();
        var lines = (await items.ListAsync(i => ids.Contains(i.ExpenseReportId), cancellationToken).ConfigureAwait(false))
            .OrderBy(i => i.ExpenseDate)
            .ThenBy(i => i.Id)
            .ToLookup(i => i.ExpenseReportId);
        var names = await staff.NamesAsync(found.Select(r => r.EmployeeUserId), cancellationToken).ConfigureAwait(false);
        var described = new List<ExpenseReportDto>(found.Count);
        foreach (var report in found)
        {
            var dto = mapper.Map<ExpenseReportDto>(report);
            described.Add(dto with
            {
                EmployeeName = names.GetValueOrDefault(report.EmployeeUserId),
                Items = mapper.Map<List<ExpenseItemDto>>(lines[report.Id].ToList()),
            });
        }

        return described;
    }
}
