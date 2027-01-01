// <copyright file="CrmOpportunityFactory.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Crm.Common;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Crm.Opportunities;

/// <summary>Creates a deal with its number, board position and first history row.</summary>
/// <param name="opportunities">The opportunities.</param>
/// <param name="placement">The placement.</param>
/// <param name="mover">The mover.</param>
/// <param name="approvals">The approvals.</param>
/// <param name="clock">The clock.</param>
public sealed class CrmOpportunityFactory(
    IRepository<CrmOpportunity> opportunities,
    CrmBoardPlacement placement,
    CrmStageMover mover,
    CrmApprovalTrigger approvals,
    IDateTimeProvider clock)
{
    /// <summary>Completes and adds a new deal; saved by the caller.</summary>
    /// <param name="deal">The deal with account, name, amount and owner.</param>
    /// <param name="stage">The first stage.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task AddAsync(CrmOpportunity deal, CrmPipelineStage stage, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(deal);
        ArgumentNullException.ThrowIfNull(stage);
        return AddCoreAsync(deal, stage, cancellationToken);
    }

    private async Task AddCoreAsync(CrmOpportunity deal, CrmPipelineStage stage, CancellationToken cancellationToken)
    {
        var now = clock.UtcNow;
        deal.OpportunityNumber = string.Create(CultureInfo.InvariantCulture, $"OPP-{now:yyyyMMdd}-{Guid.NewGuid().ToString("N")[..4].ToUpperInvariant()}");
        deal.StageId = stage.Id;
        deal.PipelineId = stage.PipelineId;
        deal.Probability = stage.DefaultProbability;
        deal.ExpectedRevenue = CrmText.Weighted(deal.Amount, deal.Probability);
        deal.Status = CrmOpportunityStatuses.Open;
        if (string.IsNullOrEmpty(deal.ForecastCategory))
        {
            deal.ForecastCategory = (string.Equals(stage.ForecastCategory, CrmForecastCategories.BestCase, StringComparison.Ordinal) || string.Equals(stage.ForecastCategory, CrmForecastCategories.Commit, StringComparison.Ordinal))
                ? stage.ForecastCategory
                : CrmForecastCategories.Pipeline;
        }

        deal.BoardPosition = await placement.NextAsync(stage.Id, cancellationToken).ConfigureAwait(false);
        await opportunities.AddAsync(deal, cancellationToken).ConfigureAwait(false);
        await approvals.StartAsync(deal, stage.Code, cancellationToken).ConfigureAwait(false);
        await mover.RecordAsync(deal, fromStageId: null, cancellationToken).ConfigureAwait(false);
    }
}
