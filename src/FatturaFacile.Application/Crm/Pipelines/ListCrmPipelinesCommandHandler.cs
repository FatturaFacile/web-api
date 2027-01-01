// <copyright file="ListCrmPipelinesCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Crm.Pipelines;

/// <summary>Handles <see cref="ListCrmPipelinesCommand"/>.</summary>
/// <param name="setup">The setup.</param>
/// <param name="pipelines">The pipelines.</param>
/// <param name="stages">The stages.</param>
/// <param name="opportunities">The opportunities.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListCrmPipelinesCommandHandler(
    CrmPipelineSetup setup,
    IRepository<CrmPipeline> pipelines,
    IRepository<CrmPipelineStage> stages,
    IRepository<CrmOpportunity> opportunities,
    IMapper mapper)
    : IRequestHandler<ListCrmPipelinesCommand, IReadOnlyList<CrmPipelineDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<CrmPipelineDto>> Handle(ListCrmPipelinesCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(cancellationToken);
    }

    private async Task<IReadOnlyList<CrmPipelineDto>> HandleCoreAsync(CancellationToken cancellationToken)
    {
        _ = await setup.EnsureDefaultAsync(cancellationToken).ConfigureAwait(false);
        var all = await pipelines.ListAsync(cancellationToken: cancellationToken).ConfigureAwait(false);
        var allStages = await stages.ListAsync(cancellationToken: cancellationToken).ConfigureAwait(false);
        var result = new List<CrmPipelineDto>();
        foreach (var pipeline in all.OrderBy(p => p.Sequence).ThenBy(p => p.Code, StringComparer.Ordinal))
        {
            var count = await opportunities.CountAsync(o => o.PipelineId == pipeline.Id, cancellationToken).ConfigureAwait(false);
            result.Add(CrmPipelinePresenter.Pipeline(mapper, pipeline, allStages.Where(s => s.PipelineId == pipeline.Id), count));
        }

        return result;
    }
}
