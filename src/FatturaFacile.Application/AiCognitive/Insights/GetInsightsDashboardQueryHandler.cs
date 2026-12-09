// <copyright file="GetInsightsDashboardQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.AiCognitive.Suggestions;
using FatturaFacile.Domain.AiCognitive;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.AiCognitive.Insights;

/// <summary>
/// Handles <see cref="GetInsightsDashboardQuery"/> (Laravel "GetPredictiveDashboardHandler"): the cash flow projection with its
/// confidence bands, the customers by payment risk, and the open recommendations and anomaly alerts of the review queue.
/// </summary>
/// <param name="signals">The statistical signals.</param>
/// <param name="suggestions">The suggestions.</param>
/// <param name="queryExecutor">The query executor.</param>
/// <param name="mapper">The mapper.</param>
public sealed class GetInsightsDashboardQueryHandler(IPredictiveSignals signals, IRepository<CognitiveSuggestion> suggestions, IQueryExecutor queryExecutor, IMapper mapper)
    : IRequestHandler<GetInsightsDashboardQuery, InsightsDashboardDto>
{
    /// <summary>The customers shown by payment risk.</summary>
    public const int PaymentRiskCount = 10;

    /// <summary>The open items read from the review queue.</summary>
    public const int MaxItems = 200;

    /// <inheritdoc/>
    public Task<InsightsDashboardDto> Handle(GetInsightsDashboardQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<InsightsDashboardDto> HandleCoreAsync(GetInsightsDashboardQuery query, CancellationToken cancellationToken)
    {
        int? horizon = GetInsightsDashboardQuery.TryParseHorizon(query.HorizonDays, out var days) ? days : null;
        string[] open = [.. SuggestionStatuses.Open];
        string[] kinds = [SuggestionKinds.CashFlowAlert, SuggestionKinds.LatePaymentRisk, SuggestionKinds.ChurnRisk, SuggestionKinds.Reorder, SuggestionKinds.Anomaly];
        var items = await queryExecutor
            .ToListAsync(
                suggestions.Query()
                    .Where(s => open.Contains(s.Status) && kinds.Contains(s.Kind))
                    .OrderBy(s => s.Priority == SuggestionPriorities.High ? 0 : s.Priority == SuggestionPriorities.Normal ? 1 : 2)
                    .ThenByDescending(s => s.CreatedAt)
                    .ThenBy(s => s.Id)
                    .Take(MaxItems),
                cancellationToken)
            .ConfigureAwait(false);
        var cash = await signals.CashFlowAsync(horizon, cancellationToken).ConfigureAwait(false);
        var risk = await signals.PaymentBehavioursAsync(cancellationToken).ConfigureAwait(false);
        return new InsightsDashboardDto(
            cash,
            [.. risk.Take(PaymentRiskCount)],
            [.. items.Where(i => !string.Equals(i.Kind, SuggestionKinds.Anomaly, StringComparison.Ordinal)).Select(mapper.Map<SuggestionDto>)],
            [.. items.Where(i => string.Equals(i.Kind, SuggestionKinds.Anomaly, StringComparison.Ordinal)).Select(mapper.Map<SuggestionDto>)]);
    }
}
