// <copyright file="PreviewPayableBatchQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Sales.Documents;
using MediatR;

namespace FatturaFacile.Application.Payables;

/// <summary>
/// Previews a payment batch without saving it (Laravel "AccountingPayablesController::preview").
/// </summary>
/// <param name="resolver">The criteria resolver.</param>
/// <param name="planner">The batch planner.</param>
/// <param name="reader">The item reader.</param>
/// <param name="batches">The batch presenter.</param>
/// <param name="calendar">The calendar of the tenant.</param>
public sealed class PreviewPayableBatchQueryHandler(
    PayableBatchCriteriaResolver resolver,
    PayableBatchPlanner planner,
    PayableItemReader reader,
    PayableBatchPresenter batches,
    ITenantCalendar calendar)
    : IRequestHandler<PreviewPayableBatchQuery, PayableBatchPreviewDto>
{
    /// <inheritdoc />
    public Task<PayableBatchPreviewDto> Handle(PreviewPayableBatchQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PayableBatchPreviewDto> HandleCoreAsync(PreviewPayableBatchQuery request, CancellationToken cancellationToken)
    {
        var criteria = await resolver.ResolveAsync(request.Criteria, cancellationToken).ConfigureAwait(false);
        var proposal = await planner.ProposeAsync(criteria, cancellationToken).ConfigureAwait(false);
        var today = await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
        var candidates = await reader.DecorateAsync(proposal.Candidates, today, cancellationToken).ConfigureAwait(false);
        var credits = await reader.DecorateAsync(proposal.Credits, today, cancellationToken).ConfigureAwait(false);
        var excluded = proposal.Plan.Excluded
            .Select(e => new PayableExcludedDto(e.OpenItemId, PayableBatchPresenter.ExcludedReason(e.Reason)))
            .Concat(proposal.InRun.Select(i => new PayableExcludedDto(i.Id, "in_batch")))
            .ToList();
        var batch = await batches.PlannedAsync(proposal.Plan, criteria.CutoffDate, criteria.Currency, criteria.IncludeSkonto, cancellationToken).ConfigureAwait(false);
        return new PayableBatchPreviewDto(
            request.Criteria.CutoffDate.Value!,
            criteria.Currency,
            [.. candidates.Select(PayableItemPresenter.Map)],
            [.. credits.Select(PayableItemPresenter.Map)],
            excluded,
            batch);
    }
}
