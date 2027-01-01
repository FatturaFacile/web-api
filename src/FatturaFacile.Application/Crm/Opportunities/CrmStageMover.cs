// <copyright file="CrmStageMover.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Crm.Common;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Crm.Opportunities;

/// <summary>Applies the rules of a stage change: loss questionnaire, probability, forecast, board order and history.</summary>
/// <param name="stages">The stages.</param>
/// <param name="history">The history.</param>
/// <param name="lossReasons">The loss reasons.</param>
/// <param name="placement">The placement.</param>
/// <param name="approvals">The approvals.</param>
/// <param name="references">The references.</param>
/// <param name="clock">The clock.</param>
public sealed class CrmStageMover(
    IRepository<CrmPipelineStage> stages,
    IRepository<CrmOpportunityStageHistory> history,
    IRepository<CrmLossReason> lossReasons,
    CrmBoardPlacement placement,
    CrmApprovalTrigger approvals,
    CrmReferences references,
    IDateTimeProvider clock)
{
    /// <summary>Names the board change of a move into a stage.</summary>
    /// <param name="target">The stage.</param>
    /// <returns>"won", "lost" or "moved".</returns>
    public static string ChangeOf(CrmPipelineStage target)
    {
        ArgumentNullException.ThrowIfNull(target);
        return target switch
        {
            { IsWon: true } => "won",
            { IsLost: true } => "lost",
            _ => "moved",
        };
    }

    /// <summary>Moves a deal to a stage; saved by the caller.</summary>
    /// <param name="deal">The tracked deal.</param>
    /// <param name="target">The target stage.</param>
    /// <param name="change">What the change asks for.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    /// <exception cref="FieldRuleViolationException">The request is not valid.</exception>
    public Task MoveAsync(CrmOpportunity deal, CrmPipelineStage target, CrmStageChange change, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(deal);
        ArgumentNullException.ThrowIfNull(target);
        ArgumentNullException.ThrowIfNull(change);
        return MoveCoreAsync(deal, target, change, cancellationToken);
    }

    /// <summary>Adds a history row for the current stage of a deal.</summary>
    /// <param name="deal">The deal.</param>
    /// <param name="fromStageId">The previous stage, if any.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task RecordAsync(CrmOpportunity deal, Guid? fromStageId, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(deal);
        return history.AddAsync(
            new CrmOpportunityStageHistory
            {
                OpportunityId = deal.Id,
                FromStageId = fromStageId,
                ToStageId = deal.StageId,
                ChangedByUserId = references.ActorId,
                Amount = deal.Amount,
                Probability = deal.Probability,
                WeightedAmount = CrmText.Weighted(deal.Amount, deal.Probability),
                LossReasonCode = deal.LossReasonCode,
                WinningCompetitor = string.Equals(deal.Status, CrmOpportunityStatuses.Lost, StringComparison.Ordinal) ? deal.Competitor : null,
            },
            cancellationToken);
    }

    private static void Close(CrmOpportunity deal, string status, decimal probability, decimal revenue, DateOnly date)
    {
        deal.Status = status;
        deal.Probability = probability;
        deal.ExpectedRevenue = revenue;
        deal.ActualCloseDate = date;
        deal.LossReasonCode = null;
        deal.LossNotes = null;
        deal.Competitor = null;
    }

    private static string Forecast(CrmPipelineStage target, string current, bool reopened)
    {
        var fallback = reopened ? CrmForecastCategories.Pipeline : current;
        return target switch
        {
            { IsWon: true } => CrmForecastCategories.Closed,
            { IsLost: true } => CrmForecastCategories.Omitted,
            { ForecastCategory: CrmForecastCategories.BestCase or CrmForecastCategories.Commit } => target.ForecastCategory,
            _ => fallback,
        };
    }

    private async Task<string?> CheckLossAsync(CrmStageChange change, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(change.Competitor))
        {
            throw new FieldRuleViolationException("crm_competitor_required", "competitor", "The winning competitor is required when a deal is lost.");
        }

        var catalog = await lossReasons.ListAsync(r => r.IsActive, cancellationToken).ConfigureAwait(false);
        if (!string.IsNullOrEmpty(change.LossReasonCode))
        {
            var reason = catalog.FirstOrDefault(r => string.Equals(r.Code, change.LossReasonCode, StringComparison.Ordinal))
                ?? throw new FieldRuleViolationException("crm_loss_reason_invalid", "loss_reason_code", "The loss reason is not valid.");
            return CrmText.Label(reason.Translations, reason.Name);
        }

        return catalog.Count > 0 || string.IsNullOrWhiteSpace(change.WinLossReason)
            ? throw new FieldRuleViolationException("crm_loss_reason_required", "loss_reason_code", "The loss reason is required when a deal is lost.")
            : null;
    }

    private async Task MoveCoreAsync(CrmOpportunity deal, CrmPipelineStage target, CrmStageChange change, CancellationToken cancellationToken)
    {
        if (target.PipelineId is not null && deal.PipelineId is not null && target.PipelineId != deal.PipelineId)
        {
            throw new FieldRuleViolationException("crm_stage_other_pipeline", "target_stage_code", "The stage belongs to another pipeline.");
        }

        var lossReason = target.IsLost ? await CheckLossAsync(change, cancellationToken).ConfigureAwait(false) : null;
        var from = await stages.GetByIdAsync(deal.StageId, cancellationToken).ConfigureAwait(false);
        var fromId = deal.StageId;
        var wasClosed = !string.Equals(deal.Status, CrmOpportunityStatuses.Open, StringComparison.Ordinal);
        deal.Amount = change.Amount ?? deal.Amount;
        await approvals.StartAsync(deal, target.Code, cancellationToken).ConfigureAwait(false);

        deal.StageId = target.Id;
        deal.PipelineId = target.PipelineId ?? deal.PipelineId;
        deal.Probability = change.Probability ?? target.DefaultProbability;
        var today = DateOnly.FromDateTime(clock.UtcNow);
        if (target.IsWon)
        {
            Close(deal, CrmOpportunityStatuses.Won, 100m, deal.Amount, change.ActualCloseDate ?? today);
            deal.WinLossReason = change.WinLossReason;
        }
        else if (target.IsLost)
        {
            Close(deal, CrmOpportunityStatuses.Lost, 0m, 0m, change.ActualCloseDate ?? today);
            deal.LossReasonCode = change.LossReasonCode;
            deal.LossNotes = change.LossNotes;
            deal.Competitor = change.Competitor;
            deal.WinLossReason = change.LossNotes ?? lossReason ?? change.WinLossReason;
        }
        else
        {
            deal.Status = CrmOpportunityStatuses.Open;
            deal.ExpectedRevenue = CrmText.Weighted(deal.Amount, deal.Probability);
            deal.ActualCloseDate = null;
            deal.WinLossReason = null;
            deal.Competitor = null;
            deal.LossReasonCode = null;
            deal.LossNotes = null;
        }

        deal.ForecastCategory = change.ForecastCategory ?? Forecast(target, deal.ForecastCategory, wasClosed || from is { IsWon: true } or { IsLost: true });
        await placement.PlaceAsync(deal, change.Position, cancellationToken).ConfigureAwait(false);
        await RecordAsync(deal, fromId, cancellationToken).ConfigureAwait(false);
    }
}
