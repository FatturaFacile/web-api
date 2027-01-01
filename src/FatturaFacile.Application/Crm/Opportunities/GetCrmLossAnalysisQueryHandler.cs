// <copyright file="GetCrmLossAnalysisQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Crm.Common;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Crm.Opportunities;

/// <summary>Handles <see cref="GetCrmLossAnalysisQuery"/>.</summary>
public sealed class GetCrmLossAnalysisQueryHandler(
    IRepository<CrmOpportunity> opportunities,
    IRepository<CrmLossReason> reasons)
    : IRequestHandler<GetCrmLossAnalysisQuery, CrmLossAnalysisDto>
{
    /// <inheritdoc/>
    public Task<CrmLossAnalysisDto> Handle(GetCrmLossAnalysisQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CrmLossAnalysisDto> HandleCoreAsync(GetCrmLossAnalysisQuery request, CancellationToken cancellationToken)
    {
        var lost = (await opportunities.ListAsync(o => o.Status == CrmOpportunityStatuses.Lost, cancellationToken).ConfigureAwait(false))
            .Where(o => (request.PipelineId is not { } pipeline || o.PipelineId == pipeline)
                && (request.From is not { } from || o.ActualCloseDate >= from)
                && (request.To is not { } to || o.ActualCloseDate <= to))
            .ToList();
        var catalog = await reasons.ListAsync(cancellationToken: cancellationToken).ConfigureAwait(false);
        var labels = catalog.ToDictionary(r => r.Code, r => CrmText.Label(r.Translations, r.Name), StringComparer.Ordinal);
        return new CrmLossAnalysisDto
        {
            TotalLost = CrmBoardReader.Totals(lost),
            ByReason =
            [
                .. lost.GroupBy(o => o.LossReasonCode ?? "unspecified", StringComparer.Ordinal)
                    .OrderByDescending(g => g.Count())
                    .ThenByDescending(g => g.Sum(o => o.Amount))
                    .Select(g => new CrmLossBucketDto
                    {
                        Code = g.Key,
                        Label = labels.GetValueOrDefault(g.Key) ?? g.First().WinLossReason ?? g.Key,
                        Count = g.Count(),
                        Amount = CrmText.Money(g.Sum(o => o.Amount)),
                    }),
            ],
            ByCompetitor =
            [
                .. lost.GroupBy(o => string.IsNullOrWhiteSpace(o.Competitor) ? "unspecified" : o.Competitor.Trim(), StringComparer.OrdinalIgnoreCase)
                    .OrderByDescending(g => g.Count())
                    .ThenByDescending(g => g.Sum(o => o.Amount))
                    .Select(g => new CrmLossBucketDto { Competitor = g.Key, Count = g.Count(), Amount = CrmText.Money(g.Sum(o => o.Amount)) }),
            ],
        };
    }
}
