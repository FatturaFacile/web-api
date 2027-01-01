// <copyright file="ChangeCrmOpportunityStageCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Crm.Common;
using FatturaFacile.Application.Realtime;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Crm.Opportunities;

/// <summary>Handles <see cref="ChangeCrmOpportunityStageCommand"/>.</summary>
/// <param name="opportunities">The opportunities.</param>
/// <param name="stages">The stages.</param>
/// <param name="mover">The mover.</param>
/// <param name="references">The references.</param>
/// <param name="presenter">The presenter.</param>
/// <param name="realtime">The realtime.</param>
/// <param name="sender">The sender.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class ChangeCrmOpportunityStageCommandHandler(
    IRepository<CrmOpportunity> opportunities,
    IRepository<CrmPipelineStage> stages,
    CrmStageMover mover,
    CrmReferences references,
    CrmOpportunityPresenter presenter,
    IRealtimePublisher realtime,
    ISender sender,
    IUnitOfWork unitOfWork)
    : IRequestHandler<ChangeCrmOpportunityStageCommand, CrmOpportunityDto>
{
    /// <inheritdoc/>
    public Task<CrmOpportunityDto> Handle(ChangeCrmOpportunityStageCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private Task<bool> HasContactAsync(Guid accountId, CancellationToken cancellationToken) =>
        references.AccountHasContactAsync(accountId, cancellationToken);

    private async Task<CrmOpportunityDto> HandleCoreAsync(ChangeCrmOpportunityStageCommand request, CancellationToken cancellationToken)
    {
        var deal = await opportunities.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(CrmOpportunity), request.Id);
        var code = request.TargetStageCode;
        var target = (await stages.ListAsync(s => s.Code == code, cancellationToken).ConfigureAwait(false)).FirstOrDefault()
            ?? throw CrmReferences.Unknown("target_stage_code");
        await mover.MoveAsync(
            deal,
            target,
            new CrmStageChange
            {
                Amount = request.Amount,
                Probability = request.Probability,
                ForecastCategory = request.ForecastCategory,
                WinLossReason = request.WinLossReason,
                LossReasonCode = request.LossReasonCode,
                LossNotes = request.LossNotes,
                Competitor = request.Competitor,
                ActualCloseDate = request.ActualCloseDate,
            },
            cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        if (target.IsWon && deal.SalesQuoteId is null && (deal.ContactId is not null || await HasContactAsync(deal.AccountId, cancellationToken).ConfigureAwait(false)))
        {
            _ = await sender.Send(new CreateCrmOpportunityQuoteCommand(deal.Id), cancellationToken).ConfigureAwait(false);
        }

        var change = CrmStageMover.ChangeOf(target);
        await realtime.PublishSalesPipelineChangedAsync(
            references.TenantId,
            new SalesPipelineChangedEvent(deal.Id, change, deal.PipelineId, deal.StageId, references.ActorId),
            cancellationToken).ConfigureAwait(false);
        var current = await opportunities.GetByIdAsync(deal.Id, cancellationToken).ConfigureAwait(false);
        return await presenter.PresentAsync(current!, cancellationToken).ConfigureAwait(false);
    }
}
