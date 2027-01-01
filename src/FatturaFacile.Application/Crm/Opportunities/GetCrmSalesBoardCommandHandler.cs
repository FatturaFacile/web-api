// <copyright file="GetCrmSalesBoardCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Crm.Pipelines;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Crm.Opportunities;

/// <summary>Handles <see cref="GetCrmSalesBoardCommand"/>.</summary>
public sealed class GetCrmSalesBoardCommandHandler(
    CrmPipelineSetup setup,
    IRepository<CrmPipeline> pipelines,
    IRepository<CrmPipelineStage> stages,
    IRepository<CrmOpportunity> opportunities,
    CrmOpportunityPresenter presenter,
    IMapper mapper)
    : IRequestHandler<GetCrmSalesBoardCommand, CrmBoardDto>
{
    /// <inheritdoc/>
    public Task<CrmBoardDto> Handle(GetCrmSalesBoardCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CrmBoardDto> HandleCoreAsync(GetCrmSalesBoardCommand request, CancellationToken cancellationToken)
    {
        var fallback = await setup.EnsureDefaultAsync(cancellationToken).ConfigureAwait(false);
        var pipeline = request.PipelineId is { } wanted
            ? await pipelines.GetByIdAsync(wanted, cancellationToken).ConfigureAwait(false) ?? throw EntityNotFoundException.For(nameof(CrmPipeline), wanted)
            : fallback;
        var pipelineId = pipeline.Id;
        var own = (await stages.ListAsync(s => s.PipelineId == pipelineId && s.IsActive, cancellationToken).ConfigureAwait(false))
            .OrderBy(s => s.Sequence)
            .ThenBy(s => s.Code, StringComparer.Ordinal)
            .ToList();
        IEnumerable<CrmOpportunity> deals = await opportunities.ListAsync(o => o.PipelineId == pipelineId, cancellationToken).ConfigureAwait(false);
        deals = deals.Where(d => (request.OwnerUserId is not { } owner || d.OwnerUserId == owner)
            && (request.From is not { } from || d.ExpectedCloseDate >= from)
            && (request.To is not { } to || d.ExpectedCloseDate <= to)
            && (string.IsNullOrEmpty(request.ForecastCategory) || string.Equals(d.ForecastCategory, request.ForecastCategory, StringComparison.Ordinal))
            && (string.IsNullOrWhiteSpace(request.Search)
                || d.Name.Contains(request.Search.Trim(), StringComparison.OrdinalIgnoreCase)
                || d.OpportunityNumber.Contains(request.Search.Trim(), StringComparison.OrdinalIgnoreCase)));
        var filtered = deals.ToList();
        var perColumn = Math.Clamp(request.PerColumn ?? 100, 1, 500);
        var columns = new List<CrmBoardColumnDto>();
        foreach (var stage in own)
        {
            var column = filtered.Where(d => d.StageId == stage.Id).OrderBy(d => d.BoardPosition).ThenBy(d => d.CreatedAt).ToList();
            columns.Add(new CrmBoardColumnDto
            {
                Stage = CrmPipelinePresenter.Stage(mapper, stage),
                Totals = CrmBoardReader.Totals(column),
                Opportunities = await presenter.PresentAsync([.. column.Take(perColumn)], cancellationToken).ConfigureAwait(false),
            });
        }

        var ids = own.Select(s => s.Id).ToHashSet();
        return new CrmBoardDto
        {
            Pipeline = CrmPipelinePresenter.Pipeline(mapper, pipeline, own, filtered.Count),
            Columns = columns,
            Totals = CrmBoardReader.Totals([.. filtered.Where(d => ids.Contains(d.StageId))]),
        };
    }
}
