// <copyright file="GetCrmPipelineQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Crm.Pipelines;

/// <summary>Handles <see cref="GetCrmPipelineQuery"/>.</summary>
/// <param name="pipelines">The pipelines.</param>
/// <param name="stages">The stages.</param>
/// <param name="opportunities">The opportunities.</param>
/// <param name="mapper">The mapper.</param>
public sealed class GetCrmPipelineQueryHandler(
    IRepository<CrmPipeline> pipelines,
    IRepository<CrmPipelineStage> stages,
    IRepository<CrmOpportunity> opportunities,
    IMapper mapper)
    : IRequestHandler<GetCrmPipelineQuery, CrmPipelineDto>
{
    /// <inheritdoc/>
    public Task<CrmPipelineDto> Handle(GetCrmPipelineQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CrmPipelineDto> HandleCoreAsync(GetCrmPipelineQuery request, CancellationToken cancellationToken)
    {
        var pipeline = await pipelines.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(CrmPipeline), request.Id);
        var own = await stages.ListAsync(s => s.PipelineId == pipeline.Id, cancellationToken).ConfigureAwait(false);
        var count = await opportunities.CountAsync(o => o.PipelineId == pipeline.Id, cancellationToken).ConfigureAwait(false);
        return CrmPipelinePresenter.Pipeline(mapper, pipeline, own, count);
    }
}
