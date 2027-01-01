// <copyright file="SaveCrmStageCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Crm.Common;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Crm.Pipelines;

/// <summary>Handles <see cref="SaveCrmStageCommand"/>.</summary>
/// <param name="stages">The stages.</param>
/// <param name="pipelines">The pipelines.</param>
/// <param name="opportunities">The opportunities.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class SaveCrmStageCommandHandler(
    IRepository<CrmPipelineStage> stages,
    IRepository<CrmPipeline> pipelines,
    IRepository<CrmOpportunity> opportunities,
    IUnitOfWork unitOfWork,
    IMapper mapper)
    : IRequestHandler<SaveCrmStageCommand, CrmStageDto>
{
    /// <inheritdoc/>
    public Task<CrmStageDto> Handle(SaveCrmStageCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static void Apply(CrmPipelineStage stage, SaveCrmStageCommand command)
    {
        stage.Name = command.Name.Value ?? stage.Name;
        stage.ForecastCategory = command.ForecastCategory.Value ?? stage.ForecastCategory;
        stage.Translations = command.Translations.HasValue ? CrmText.Json(command.Translations.Value) : stage.Translations;
        stage.Sequence = command.Sequence.Value ?? stage.Sequence;
        stage.DefaultProbability = command.DefaultProbability.Value ?? stage.DefaultProbability;
        stage.IsWon = command.IsWon.Value ?? stage.IsWon;
        stage.IsLost = command.IsLost.Value ?? stage.IsLost;
        stage.StaleDays = command.StaleDays.Value ?? stage.StaleDays;
        stage.IsActive = command.IsActive.Value ?? stage.IsActive;
    }

    private async Task<CrmStageDto> HandleCoreAsync(SaveCrmStageCommand request, CancellationToken cancellationToken)
    {
        CrmPipelineStage stage;
        if (request.Id is { } id)
        {
            stage = await stages.GetByIdAsync(id, cancellationToken).ConfigureAwait(false)
                ?? throw EntityNotFoundException.For(nameof(CrmPipelineStage), id);
            stages.Update(stage);
        }
        else
        {
            var code = request.Code.Value!;
            if (await stages.AnyAsync(s => s.Code == code, cancellationToken).ConfigureAwait(false))
            {
                throw new FieldRuleViolationException("crm_code_taken", "code", "The code is already in use.");
            }

            stage = new CrmPipelineStage { Code = code };
            if (request.PipelineId.Value is { } pipelineId)
            {
                if (!await pipelines.AnyAsync(p => p.Id == pipelineId, cancellationToken).ConfigureAwait(false))
                {
                    throw CrmReferences.Unknown("pipeline_id");
                }

                stage.PipelineId = pipelineId;
            }

            await stages.AddAsync(stage, cancellationToken).ConfigureAwait(false);
        }

        Apply(stage, request);
        if (stage.IsWon && stage.IsLost)
        {
            throw new FieldRuleViolationException("crm_stage_won_and_lost", "is_lost", "A stage cannot be both won and lost.");
        }

        int? repriced = null;
        if (request.Id is not null)
        {
            repriced = 0;
            if (request.RepriceOpenOpportunities.Value == true && request.DefaultProbability.HasValue)
            {
                foreach (var deal in await opportunities.ListAsync(o => o.StageId == stage.Id && o.Status == CrmOpportunityStatuses.Open, cancellationToken).ConfigureAwait(false))
                {
                    deal.Probability = stage.DefaultProbability;
                    deal.ExpectedRevenue = CrmText.Weighted(deal.Amount, deal.Probability);
                    opportunities.Update(deal);
                    repriced++;
                }
            }
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        var dto = CrmPipelinePresenter.Stage(mapper, stage);
        dto.RepricedOpportunities = repriced;
        return dto;
    }
}
