// <copyright file="GetMarginSummaryQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Controlling.Budgets;
using MediatR;

namespace FatturaFacile.Application.Controlling.Margins;

/// <summary>Handles <see cref="GetMarginSummaryQuery"/>.</summary>
/// <param name="reader">The reader of the facts.</param>
/// <param name="plans">The budget and rolling forecast baselines.</param>
public sealed class GetMarginSummaryQueryHandler(MarginReader reader, PlanBaselineReader plans) : IRequestHandler<GetMarginSummaryQuery, MarginSummaryDto>
{
    /// <inheritdoc/>
    public Task<MarginSummaryDto> Handle(GetMarginSummaryQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(reader.Select(request.Filter), cancellationToken);
    }

    private async Task<MarginSummaryDto> HandleCoreAsync(MarginSelection selection, CancellationToken cancellationToken)
    {
        var rows = await reader.ReadAsync(selection, selection.From, selection.To, cancellationToken).ConfigureAwait(false);
        var summary = new MarginSummaryDto
        {
            DateFrom = selection.From,
            DateTo = selection.To,
            MarginTier = selection.Tier,
            CompareMode = selection.CompareMode,
            Totals = MarginCalculator.Metrics(rows, selection.Tier),
        };
        if (string.Equals(selection.CompareMode, MarginContract.NoComparison, StringComparison.Ordinal))
        {
            return summary;
        }

        MarginMetricsDto? baseline = null;
        if (selection.ComparesWithPlan)
        {
            var planned = await plans.ReadAsync(selection, column: null, cancellationToken).ConfigureAwait(false);
            baseline = planned.GetValueOrDefault(string.Empty);
        }
        else if (selection.BaselinePeriod() is { } period)
        {
            var previous = await reader.ReadAsync(selection, period.From, period.To, cancellationToken).ConfigureAwait(false);
            baseline = MarginCalculator.Metrics(previous, selection.Tier);
        }

        baseline ??= MarginCalculator.Metrics([], selection.Tier);
        return summary with { Baseline = baseline, Deltas = MarginCalculator.Deltas(summary.Totals, baseline) };
    }
}
