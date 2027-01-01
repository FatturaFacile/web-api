// <copyright file="MoveCrmOpportunityCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Crm.Common;
using FatturaFacile.Application.Realtime;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Crm.Opportunities;

/// <summary>Handles <see cref="MoveCrmOpportunityCommand"/>.</summary>
public sealed class MoveCrmOpportunityCommandHandler(
    IRepository<CrmOpportunity> opportunities,
    IRepository<CrmPipelineStage> stages,
    CrmBoardPlacement placement,
    CrmStageMover mover,
    CrmReferences references,
    CrmOpportunityPresenter presenter,
    IRealtimePublisher realtime,
    IUnitOfWork unitOfWork)
    : IRequestHandler<MoveCrmOpportunityCommand, CrmMoveResultDto>
{
    /// <inheritdoc/>
    public Task<CrmMoveResultDto> Handle(MoveCrmOpportunityCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CrmMoveResultDto> HandleCoreAsync(MoveCrmOpportunityCommand request, CancellationToken cancellationToken)
    {
        var deal = await opportunities.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(CrmOpportunity), request.Id);
        var target = await stages.GetByIdAsync(request.StageId!.Value, cancellationToken).ConfigureAwait(false)
            ?? throw CrmReferences.Unknown("stage_id");
        var source = deal.StageId;
        string change;
        if (target.Id == source)
        {
            await placement.PlaceAsync(deal, request.Position, cancellationToken).ConfigureAwait(false);
            change = "reordered";
        }
        else
        {
            await mover.MoveAsync(
                deal,
                target,
                new CrmStageChange
                {
                    Position = request.Position,
                    Probability = request.Probability,
                    ForecastCategory = request.ForecastCategory,
                    LossReasonCode = request.LossReasonCode,
                    LossNotes = request.LossNotes,
                    Competitor = request.Competitor,
                },
                cancellationToken).ConfigureAwait(false);
            change = target.IsWon ? "won" : target.IsLost ? "lost" : "moved";
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        var totals = new Dictionary<string, CrmColumnTotalsDto>(StringComparer.Ordinal);
        foreach (var stageId in new[] { source, target.Id }.Distinct())
        {
            var column = await opportunities.ListAsync(o => o.StageId == stageId, cancellationToken).ConfigureAwait(false);
            totals[stageId.ToString()] = CrmBoardReader.Totals(column);
        }

        await realtime.PublishSalesPipelineChangedAsync(
            references.TenantId,
            new SalesPipelineChangedEvent(deal.Id, change, deal.PipelineId, deal.StageId, references.ActorId),
            cancellationToken).ConfigureAwait(false);
        return new CrmMoveResultDto
        {
            Opportunity = await presenter.PresentAsync(deal, cancellationToken).ConfigureAwait(false),
            StageTotals = totals,
        };
    }
}
