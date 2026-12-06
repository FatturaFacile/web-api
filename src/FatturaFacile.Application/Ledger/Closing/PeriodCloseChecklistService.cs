// <copyright file="PeriodCloseChecklistService.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Ledger.Closing;

/// <summary>
/// The close checklist of a fiscal period (Laravel "PeriodCloseChecklistService"): the automatic checks read from the journals plus
/// the tasks the users add. The blocking items stop the closing of the period: unposted drafts, journals waiting for approval,
/// recurring runs and automatic reversals due in the period and not yet posted, unbalanced entries and the open blocking tasks.
/// The other checks are informative.
/// </summary>
/// <param name="reader">The journal reader.</param>
/// <param name="tasks">The close task repository.</param>
public sealed class PeriodCloseChecklistService(IPeriodCloseLedgerReader reader, IRepository<PeriodCloseTask> tasks)
{
    /// <summary>
    /// Builds the checklist of a period.
    /// </summary>
    /// <param name="period">The period.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The checks and the tasks of the period, and whether it can be closed.</returns>
    public Task<PeriodCloseChecklistDto> ChecklistAsync(FiscalPeriod period, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(period);
        return ChecklistCoreAsync(period, cancellationToken);
    }

    /// <summary>
    /// Lists the messages of the blocking items not yet cleared.
    /// </summary>
    /// <param name="period">The period.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The messages; empty when the period can be closed.</returns>
    public Task<IReadOnlyList<string>> BlockingIssuesAsync(FiscalPeriod period, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(period);
        return BlockingIssuesCoreAsync(period, cancellationToken);
    }

    private async Task<PeriodCloseChecklistDto> ChecklistCoreAsync(FiscalPeriod period, CancellationToken cancellationToken)
    {
        var checks = PeriodCloseCheckDto.From(await reader.ReadAsync(period, cancellationToken).ConfigureAwait(false));
        var periodTasks = await TasksAsync(period, cancellationToken).ConfigureAwait(false);
        var canClose = !periodTasks.Any(t => t.IsOpenBlocking) && !checks.Any(c => c.StopsClosing);
        return new PeriodCloseChecklistDto(period.Id, period.PeriodName, period.Status, canClose, checks, [.. periodTasks.Select(PeriodCloseTaskDto.From)]);
    }

    private async Task<IReadOnlyList<string>> BlockingIssuesCoreAsync(FiscalPeriod period, CancellationToken cancellationToken)
    {
        var checks = PeriodCloseCheckDto.From(await reader.ReadAsync(period, cancellationToken).ConfigureAwait(false));
        List<string> issues = [.. checks.Where(c => c.StopsClosing).Select(c => string.Create(CultureInfo.InvariantCulture, $"{c.Label} ({c.Count})."))];
        var openTasks = (await TasksAsync(period, cancellationToken).ConfigureAwait(false)).Count(t => t.IsOpenBlocking);
        if (openTasks > 0)
        {
            issues.Add(string.Create(CultureInfo.InvariantCulture, $"Blocking close tasks still open ({openTasks})."));
        }

        return issues;
    }

    private async Task<IReadOnlyList<PeriodCloseTask>> TasksAsync(FiscalPeriod period, CancellationToken cancellationToken)
    {
        var periodId = period.Id;
        var list = await tasks.ListAsync(t => t.FiscalPeriodId == periodId, cancellationToken).ConfigureAwait(false);
        return [.. list.OrderBy(t => t.CreatedAt).ThenBy(t => t.Id)];
    }
}
