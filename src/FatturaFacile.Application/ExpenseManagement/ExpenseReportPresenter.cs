// <copyright file="ExpenseReportPresenter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Platform.Access;
using FatturaFacile.Domain.ExpenseManagement;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.ExpenseManagement;

/// <summary>Builds the expense reports shown by the API: a summary for the lists and the whole report with its lines, allowances, history and payouts.</summary>
/// <param name="lines">The expense lines.</param>
/// <param name="categories">The expense categories.</param>
/// <param name="children">The allowances, payouts and mileage claims of a report.</param>
/// <param name="logs">The history of the reports.</param>
/// <param name="users">The users of the company.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ExpenseReportPresenter(
    IRepository<ExpenseLine> lines,
    IRepository<ExpenseCategory> categories,
    ExpenseReportChildren children,
    IRepository<ExpenseAuditLog> logs,
    IUserDirectory users,
    IMapper mapper)
{
    private static readonly string[] Decidable = [ExpenseReportStatuses.Submitted, ExpenseReportStatuses.UnderReview];
    private static readonly string[] Payable = [ExpenseReportStatuses.Approved, ExpenseReportStatuses.Posted];

    /// <summary>Builds the summary of a report for a list.</summary>
    /// <param name="report">The report.</param>
    /// <param name="context">The context of the page.</param>
    /// <returns>The summary.</returns>
    public static ExpenseClaimDto Summary(ExpenseReport report, ExpenseReportListContext context)
    {
        ArgumentNullException.ThrowIfNull(report);
        ArgumentNullException.ThrowIfNull(context);
        var (total, blocking) = context.Violations.GetValueOrDefault(report.Id);
        return Build(report, context.Viewer, context.Names.GetValueOrDefault(report.UserId), total, blocking);
    }

    /// <summary>Loads what the rows of a page need.</summary>
    /// <param name="reports">The reports of the page.</param>
    /// <param name="viewer">Who looks at the reports.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The context.</returns>
    public Task<ExpenseReportListContext> LoadAsync(IReadOnlyCollection<ExpenseReport> reports, ExpenseViewer viewer, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(reports);
        ArgumentNullException.ThrowIfNull(viewer);
        return LoadCoreAsync(reports, viewer, cancellationToken);
    }

    /// <summary>Builds the whole report.</summary>
    /// <param name="report">The report.</param>
    /// <param name="viewer">Who looks at the report.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The report with its lines, allowances, history and payouts.</returns>
    public Task<ExpenseClaimDto> DetailAsync(ExpenseReport report, ExpenseViewer viewer, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(report);
        ArgumentNullException.ThrowIfNull(viewer);
        return DetailCoreAsync(report, viewer, cancellationToken);
    }

    /// <summary>Shows a single line with its category and its journey.</summary>
    /// <param name="line">The line.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The line with its category and journey.</returns>
    public Task<ExpenseClaimLineDto> LineAsync(ExpenseLine line, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(line);
        return LineCoreAsync(line, cancellationToken);
    }

    private static ExpenseClaimDto Build(ExpenseReport report, ExpenseViewer viewer, string? name, int violations, int blocking)
    {
        var editable = ExpenseReportAccess.CanEdit(report, viewer);
        var decidable = Decidable.Contains(report.Status, StringComparer.Ordinal);
        var payable = Payable.Contains(report.Status, StringComparer.Ordinal);
        return new ExpenseClaimDto
        {
            Id = report.Id,
            ReportNumber = report.ReportNumber,
            Title = report.Title,
            EmployeeId = report.EmployeeId,
            Employee = name is null ? null : new ExpenseEmployeeDto(report.UserId, name),
            UserId = report.UserId,
            CostCenterId = report.CostCenterId,
            CompanyId = report.CompanyId,
            Jurisdiction = report.Jurisdiction,
            PeriodStart = report.PeriodStart,
            PeriodEnd = report.PeriodEnd,
            Currency = report.Currency,
            Status = report.Status,
            TotalAmount = report.TotalAmount,
            ApprovedAmount = report.ApprovedAmount,
            ReimbursableAmount = report.ReimbursableAmount,
            NonReimbursableAmount = report.NonReimbursableAmount,
            TaxableAmount = report.TaxableAmount,
            SubmittedAt = report.SubmittedAt,
            ApprovedBy = report.ApprovedBy,
            ApprovedAt = report.ApprovedAt,
            RejectionReason = report.RejectionReason,
            PostedAt = report.PostedAt,
            ReimbursedAt = report.ReimbursedAt,
            ViolationsCount = violations,
            BlockingViolationsCount = blocking,
            Abilities = new ExpenseClaimAbilitiesDto(editable, editable, viewer.IsManager && decidable, viewer.IsFinance && payable),
        };
    }

    private ExpenseClaimLineDto Line(ExpenseLine row, ExpenseCategory? category, ExpenseMileageClaim? claim)
    {
        var dto = mapper.Map<ExpenseClaimLineDto>(row) with { Mileage = claim is null ? null : mapper.Map<ExpenseClaimMileageDto>(claim) };
        return category is null ? dto : dto with { Category = new ExpenseClaimCategoryDto(category.Id, category.Code, "expenseManagement.category." + category.Code) };
    }

    private async Task<ExpenseClaimLineDto> LineCoreAsync(ExpenseLine line, CancellationToken cancellationToken)
    {
        var lineId = line.Id;
        var category = await categories.GetByIdAsync(line.CategoryId, cancellationToken).ConfigureAwait(false);
        var claim = await children.MileageOfLineAsync(lineId, cancellationToken).ConfigureAwait(false);
        return Line(line, category, claim);
    }

    private async Task<ExpenseReportListContext> LoadCoreAsync(IReadOnlyCollection<ExpenseReport> reports, ExpenseViewer viewer, CancellationToken cancellationToken)
    {
        var reportIds = reports.Select(r => r.Id).ToList();
        var rows = reportIds.Count == 0
            ? []
            : await lines.ListAsync(l => reportIds.Contains(l.ExpenseReportId), cancellationToken).ConfigureAwait(false);
        var violations = rows
            .GroupBy(l => l.ExpenseReportId)
            .ToDictionary(g => g.Key, g => (Total: g.Count(l => ExpenseViolations.Parse(l.PolicyViolationsJson).Count > 0), Blocking: g.Count(ExpenseViolations.HasBlocking)));
        return new ExpenseReportListContext(viewer, await NamesAsync(reports.Select(r => r.UserId), cancellationToken).ConfigureAwait(false), violations);
    }

    private async Task<ExpenseClaimDto> DetailCoreAsync(ExpenseReport report, ExpenseViewer viewer, CancellationToken cancellationToken)
    {
        var reportId = report.Id;
        var rows = (await lines.ListAsync(l => l.ExpenseReportId == reportId, cancellationToken).ConfigureAwait(false))
            .OrderBy(l => l.ExpenseDate)
            .ThenBy(l => l.Id)
            .ToList();
        var categoryIds = rows.Select(l => l.CategoryId).Distinct().ToList();
        var known = categoryIds.Count == 0
            ? []
            : (await categories.ListAsync(c => categoryIds.Contains(c.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(c => c.Id);
        var allowances = await children.PerDiemsAsync(reportId, cancellationToken).ConfigureAwait(false);
        var history = await logs.ListAsync(a => a.ExpenseReportId == reportId, cancellationToken).ConfigureAwait(false);
        var paid = await children.PayoutsAsync(reportId, cancellationToken).ConfigureAwait(false);
        var names = await NamesAsync([report.UserId], cancellationToken).ConfigureAwait(false);
        var claims = await children.MileageByLineAsync(reportId, cancellationToken).ConfigureAwait(false);
        List<ExpenseClaimLineDto> mapped = [];
        foreach (var line in rows)
        {
            mapped.Add(Line(line, known.GetValueOrDefault(line.CategoryId), claims.GetValueOrDefault(line.Id)));
        }

        return Build(
            report,
            viewer,
            names.GetValueOrDefault(report.UserId),
            rows.Count(l => ExpenseViolations.Parse(l.PolicyViolationsJson).Count > 0),
            rows.Count(ExpenseViolations.HasBlocking)) with
        {
            Lines = mapped,
            PerDiems = [.. allowances.OrderBy(p => p.TripStartAt).ThenBy(p => p.Id).Select(mapper.Map<ExpenseClaimPerDiemDto>)],
            Audit = [.. history.OrderBy(a => a.CreatedAt).ThenBy(a => a.Id).Select(mapper.Map<ExpenseClaimAuditDto>)],
            Payouts = [.. paid.OrderBy(p => p.CreatedAt).ThenBy(p => p.Id).Select(mapper.Map<ExpenseClaimPayoutDto>)],
        };
    }

    private async Task<IReadOnlyDictionary<Guid, string>> NamesAsync(IEnumerable<Guid> userIds, CancellationToken cancellationToken)
    {
        Dictionary<Guid, string> names = [];
        foreach (var id in userIds.Distinct())
        {
            if (await users.FindAsync(id, cancellationToken).ConfigureAwait(false) is { } info)
            {
                names[id] = info.Name;
            }
        }

        return names;
    }
}
