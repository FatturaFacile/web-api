// <copyright file="DeleteCrmPipelineCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Crm.Pipelines;

/// <summary>Handles <see cref="DeleteCrmPipelineCommand"/>.</summary>
/// <param name="pipelines">The pipelines.</param>
/// <param name="stages">The stages.</param>
/// <param name="opportunities">The opportunities.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DeleteCrmPipelineCommandHandler(
    IRepository<CrmPipeline> pipelines,
    IRepository<CrmPipelineStage> stages,
    IRepository<CrmOpportunity> opportunities,
    IUnitOfWork unitOfWork)
    : IRequestHandler<DeleteCrmPipelineCommand, Unit>
{
    /// <inheritdoc/>
    public Task<Unit> Handle(DeleteCrmPipelineCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<Unit> HandleCoreAsync(DeleteCrmPipelineCommand request, CancellationToken cancellationToken)
    {
        var pipeline = await pipelines.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(CrmPipeline), request.Id);
        if (pipeline.IsDefault)
        {
            throw new FieldRuleViolationException("crm_default_pipeline_required", "pipeline", "The default pipeline cannot be deactivated or deleted.");
        }

        if (await opportunities.AnyAsync(o => o.PipelineId == pipeline.Id, cancellationToken).ConfigureAwait(false))
        {
            throw new FieldRuleViolationException("crm_pipeline_in_use", "pipeline", "The pipeline has opportunities and cannot be deleted.");
        }

        foreach (var stage in await stages.ListAsync(s => s.PipelineId == pipeline.Id, cancellationToken).ConfigureAwait(false))
        {
            stages.Remove(stage);
        }

        pipelines.Remove(pipeline);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return Unit.Value;
    }
}
