// <copyright file="ListCrmStagesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Crm.Pipelines;

/// <summary>Handles <see cref="ListCrmStagesQuery"/>.</summary>
/// <param name="stages">The stages.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListCrmStagesQueryHandler(
    IRepository<CrmPipelineStage> stages,
    IMapper mapper)
    : IRequestHandler<ListCrmStagesQuery, IReadOnlyList<CrmStageDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<CrmStageDto>> Handle(ListCrmStagesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<CrmStageDto>> HandleCoreAsync(ListCrmStagesQuery request, CancellationToken cancellationToken)
    {
        var all = request.PipelineId is { } pipelineId
            ? await stages.ListAsync(s => s.PipelineId == pipelineId, cancellationToken).ConfigureAwait(false)
            : await stages.ListAsync(cancellationToken: cancellationToken).ConfigureAwait(false);
        return [.. all.OrderBy(s => s.Sequence).ThenBy(s => s.Code, StringComparer.Ordinal).Select(s => CrmPipelinePresenter.Stage(mapper, s))];
    }
}
