// <copyright file="ListPolicyViolationsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Platform.Access;
using FatturaFacile.Domain.ExpenseManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ExpenseManagement;

/// <summary>Handles <see cref="ListPolicyViolationsQuery"/>.</summary>
/// <param name="reports">The expense reports.</param>
/// <param name="lines">The expense lines.</param>
/// <param name="actors">The actors.</param>
/// <param name="users">The user directory.</param>
public sealed class ListPolicyViolationsQueryHandler(IRepository<ExpenseReport> reports, IRepository<ExpenseLine> lines, ExpenseActors actors, IUserDirectory users)
    : IRequestHandler<ListPolicyViolationsQuery, GridPagedResult<ExpenseViolationRowDto>>
{
    private const int DefaultPerPage = 25;
    private const int MaxLines = 2000;

    /// <inheritdoc/>
    public Task<GridPagedResult<ExpenseViolationRowDto>> Handle(ListPolicyViolationsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static bool Visible(ExpenseReport report, bool manager, Guid me, Guid? employeeId)
    {
        var allowed = manager || report.UserId == me;
        return allowed && (employeeId is not { } employee || report.EmployeeId == employee || report.UserId == employee);
    }

    private async Task<GridPagedResult<ExpenseViolationRowDto>> HandleCoreAsync(ListPolicyViolationsQuery request, CancellationToken cancellationToken)
    {
        await actors.EnsureMemberAsync(cancellationToken).ConfigureAwait(false);
        var manager = await actors.IsManagerAsync(cancellationToken).ConfigureAwait(false);
        var me = actors.RequireUserId();
        var candidates = await reports.ListAsync(
            r => r.Status != ExpenseReportStatuses.Cancelled && (request.ReportId == null || r.Id == request.ReportId),
            cancellationToken).ConfigureAwait(false);
        var owned = candidates
            .Where(r => Visible(r, manager, me, request.EmployeeId))
            .ToDictionary(r => r.Id);
        var ids = owned.Keys.ToList();
        var flagged = ids.Count == 0
            ? []
            : await lines.ListAsync(l => l.PolicyViolationsJson != null && ids.Contains(l.ExpenseReportId), cancellationToken).ConfigureAwait(false);
        var severity = string.IsNullOrEmpty(request.Severity) ? null : request.Severity;
        var rows = flagged
            .OrderByDescending(l => l.ExpenseDate)
            .ThenBy(l => l.Id)
            .Take(MaxLines)
            .Select(l => (Line: l, Violations: ExpenseViolations.Parse(l.PolicyViolationsJson).Where(v => severity is null || string.Equals(v.Severity, severity, StringComparison.Ordinal)).ToList()))
            .Where(x => x.Violations.Count > 0)
            .ToList();

        var perPage = request.PerPage ?? DefaultPerPage;
        var page = Math.Max(1, request.Page);
        var slice = rows.Skip((page - 1) * perPage).Take(perPage).ToList();
        var names = new Dictionary<Guid, string>();
        foreach (var userId in slice.Select(x => owned[x.Line.ExpenseReportId].UserId).Distinct())
        {
            if (await users.FindAsync(userId, cancellationToken).ConfigureAwait(false) is { } info)
            {
                names[userId] = info.Name;
            }
        }

        var items = slice.ConvertAll(x =>
        {
            var report = owned[x.Line.ExpenseReportId];
            return new ExpenseViolationRowDto(
                x.Line.Id,
                report.Id,
                report.ReportNumber,
                names.TryGetValue(report.UserId, out var name) ? new ExpenseEmployeeDto(report.UserId, name) : null,
                x.Line.ExpenseDate,
                x.Line.MerchantName,
                x.Line.AmountInBaseCurrency,
                x.Violations);
        });
        return new GridPagedResult<ExpenseViolationRowDto>(items, rows.Count, page, perPage);
    }
}
