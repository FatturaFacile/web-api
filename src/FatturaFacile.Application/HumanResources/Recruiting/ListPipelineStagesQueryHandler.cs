// <copyright file="ListPipelineStagesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.HumanResources.Recruiting;

/// <summary>Handles <see cref="ListPipelineStagesQuery"/>.</summary>
/// <param name="pipeline">The pipeline.</param>
public sealed class ListPipelineStagesQueryHandler(RecruitingPipeline pipeline) : IRequestHandler<ListPipelineStagesQuery, IReadOnlyList<PipelineStageDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<PipelineStageDto>> Handle(ListPipelineStagesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(cancellationToken);
    }

    private async Task<IReadOnlyList<PipelineStageDto>> HandleCoreAsync(CancellationToken cancellationToken)
    {
        var stages = await pipeline.StagesAsync(cancellationToken).ConfigureAwait(false);
        return [.. stages.Select(RecruitingViews.StageOf)];
    }
}
