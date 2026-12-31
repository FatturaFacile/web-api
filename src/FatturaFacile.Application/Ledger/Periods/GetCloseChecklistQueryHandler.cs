// <copyright file="GetCloseChecklistQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Closing;
using FatturaFacile.Application.Ledger.FiscalYears;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Ledger.Periods;

/// <summary>
/// Handles <see cref="GetCloseChecklistQuery"/>: the ledger checks and close tasks of the period, the controlled subledgers and the
/// currency revaluation, which blocks only at the end of the year.
/// </summary>
/// <param name="periods">The fiscal period repository.</param>
/// <param name="checklist">The ledger checklist.</param>
/// <param name="preconditions">The close preconditions.</param>
public sealed class GetCloseChecklistQueryHandler(
    IRepository<FiscalPeriod> periods,
    PeriodCloseChecklistService checklist,
    IYearEndPreconditions preconditions) : IRequestHandler<GetCloseChecklistQuery, CloseChecklistDto>
{
    /// <inheritdoc/>
    public Task<CloseChecklistDto> Handle(GetCloseChecklistQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static CloseChecklistItemDto Item(string code, string label, bool blocking, int count) =>
        new(code, label, blocking, count == 0, count);

    private async Task<CloseChecklistDto> HandleCoreAsync(GetCloseChecklistQuery query, CancellationToken cancellationToken)
    {
        var period = await periods.GetByIdAsync(query.PeriodId, cancellationToken).ConfigureAwait(false) ?? throw FiscalCalendarErrors.PeriodMissing();
        var ledger = await checklist.ChecklistAsync(period, cancellationToken).ConfigureAwait(false);
        var items = ledger.Checks
            .Select(c => new CloseChecklistItemDto(c.Code, c.Label, c.Blocking, c.Passed, c.Count))
            .ToList();
        var openTasks = ledger.Tasks.Count(t => t.IsBlocking && string.Equals(t.Status, PeriodCloseTaskStatuses.Open, StringComparison.Ordinal));
        items.Add(Item("close_tasks", "Blocking close tasks completed", blocking: true, openTasks));

        var open = period.IsClosed ? [] : await preconditions.OpenSubledgersAsync([period], cancellationToken).ConfigureAwait(false);
        foreach (var module in FiscalCalendarRules.ControlledSubledgers)
        {
            var code = "subledger_" + module.ToLowerInvariant();
            items.Add(Item(code, $"Subledger {module} closed", blocking: true, open.Contains(module, StringComparer.Ordinal) ? 1 : 0));
        }

        var yearId = period.FiscalYearId;
        var lastRegular = period.PeriodNumber == FiscalCalendarRules.LastRegularPeriodNumber
            || !await periods.AnyAsync(p => p.FiscalYearId == yearId && p.StartDate > period.EndDate, cancellationToken).ConfigureAwait(false);
        var pending = await preconditions.IsRevaluationPendingAsync(period.EndDate, cancellationToken).ConfigureAwait(false);
        items.Add(Item("fx_revaluation", "Foreign currency open items revalued", lastRegular, pending ? 1 : 0));

        return new CloseChecklistDto(period.Id, period.PeriodName, period.Status, items.TrueForAll(i => i.Passed || !i.Blocking), items);
    }
}
