// <copyright file="SaveCrmPipelineCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Crm.Common;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Crm.Pipelines;

/// <summary>Handles <see cref="SaveCrmPipelineCommand"/>.</summary>
/// <param name="setup">The setup.</param>
/// <param name="pipelines">The pipelines.</param>
/// <param name="stages">The stages.</param>
/// <param name="opportunities">The opportunities.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class SaveCrmPipelineCommandHandler(
    CrmPipelineSetup setup,
    IRepository<CrmPipeline> pipelines,
    IRepository<CrmPipelineStage> stages,
    IRepository<CrmOpportunity> opportunities,
    IUnitOfWork unitOfWork,
    IMapper mapper)
    : IRequestHandler<SaveCrmPipelineCommand, CrmPipelineDto>
{
    /// <inheritdoc/>
    public Task<CrmPipelineDto> Handle(SaveCrmPipelineCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static void Apply(CrmPipeline pipeline, SaveCrmPipelineCommand command)
    {
        pipeline.Name = command.Name.Value ?? pipeline.Name;
        pipeline.BusinessLine = command.BusinessLine.Or(pipeline.BusinessLine);
        pipeline.Market = command.Market.Or(pipeline.Market);
        pipeline.Currency = command.Currency.Value?.ToUpperInvariant() ?? pipeline.Currency;
        pipeline.Translations = command.Translations.HasValue ? CrmText.Json(command.Translations.Value) : pipeline.Translations;
        pipeline.Sequence = command.Sequence.Value ?? pipeline.Sequence;
        pipeline.IsActive = command.IsActive.Value ?? pipeline.IsActive;
    }

    private async Task<CrmPipelineDto> HandleCoreAsync(SaveCrmPipelineCommand request, CancellationToken cancellationToken)
    {
        CrmPipeline pipeline;
        if (request.Id is { } id)
        {
            pipeline = await pipelines.GetByIdAsync(id, cancellationToken).ConfigureAwait(false)
                ?? throw EntityNotFoundException.For(nameof(CrmPipeline), id);
            if (pipeline.IsDefault && request.IsActive.HasValue && request.IsActive.Value == false)
            {
                throw new FieldRuleViolationException("crm_default_pipeline_required", "is_active", "The default pipeline cannot be deactivated or deleted.");
            }

            pipelines.Update(pipeline);
        }
        else
        {
            var code = request.Code.Value!;
            if (await pipelines.AnyAsync(p => p.Code == code, cancellationToken).ConfigureAwait(false))
            {
                throw new FieldRuleViolationException("crm_code_taken", "code", "The code is already in use.");
            }

            pipeline = new CrmPipeline { Code = code };
            await pipelines.AddAsync(pipeline, cancellationToken).ConfigureAwait(false);
        }

        Apply(pipeline, request);
        if (request.Id is null && request.InstallStandardStages.Value == true)
        {
            var prefix = pipeline.Code[..Math.Min(12, pipeline.Code.Length)] + "_";
            _ = await setup.InstallStagesAsync(pipeline.Id, prefix, cancellationToken).ConfigureAwait(false);
        }

        if (request.IsDefault.Value == true && !pipeline.IsDefault)
        {
            foreach (var other in await pipelines.ListAsync(p => p.IsDefault && p.Id != pipeline.Id, cancellationToken).ConfigureAwait(false))
            {
                other.IsDefault = false;
                pipelines.Update(other);
            }

            pipeline.IsDefault = true;
            pipeline.IsActive = true;
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        var own = await stages.ListAsync(s => s.PipelineId == pipeline.Id, cancellationToken).ConfigureAwait(false);
        var count = await opportunities.CountAsync(o => o.PipelineId == pipeline.Id, cancellationToken).ConfigureAwait(false);
        return CrmPipelinePresenter.Pipeline(mapper, pipeline, own, count);
    }
}
