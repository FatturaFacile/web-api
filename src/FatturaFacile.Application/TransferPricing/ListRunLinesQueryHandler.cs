// <copyright file="ListRunLinesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.TransferPricing;
using MediatR;

namespace FatturaFacile.Application.TransferPricing;

/// <summary>Handles <see cref="ListRunLinesQuery"/>.</summary>
/// <param name="runs">The runs.</param>
/// <param name="lines">The run lines.</param>
/// <param name="gridQuery">The grid.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListRunLinesQueryHandler(RunWriter runs, IRepository<TransferPricingRunLine> lines, IGridQuery gridQuery, IMapper mapper)
    : IRequestHandler<ListRunLinesQuery, GridResult<RunLineDto>>
{
    private static readonly GridColumnMap<TransferPricingRunLine> Columns = new GridColumnMap<TransferPricingRunLine>()
        .Add("posting_date", l => l.PostingDate)
        .Add("cost_classification", l => l.CostClassification)
        .Add("account_code", l => l.AccountCode)
        .Add("source_description", l => l.SourceDescription);

    /// <inheritdoc/>
    public Task<GridResult<RunLineDto>> Handle(ListRunLinesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<RunLineDto>> HandleCoreAsync(ListRunLinesQuery request, CancellationToken cancellationToken)
    {
        var runId = (await runs.RequireAsync(request.RunId, cancellationToken).ConfigureAwait(false)).Id;
        var query = lines.Query().Where(l => l.RunId == runId);
        if (request.AgreementId is { } agreement)
        {
            query = query.Where(l => l.AgreementId == agreement);
        }

        if (request.CostClassification is { } classification)
        {
            query = query.Where(l => l.CostClassification == classification);
        }

        if (!string.IsNullOrWhiteSpace(request.Search))
        {
#pragma warning disable CA1304, CA1311, CA1862, MA0011, S1449 // Translated to SQL lower(): a StringComparison cannot be translated by either provider.
            var term = request.Search.Trim().ToLower();
            query = query.Where(l => (l.SourceDescription != null && l.SourceDescription.ToLower().Contains(term))
                || (l.AccountCode != null && l.AccountCode.ToLower().Contains(term)));
#pragma warning restore CA1304, CA1311, CA1862, MA0011, S1449
        }

        var result = await gridQuery.ExecuteAsync(
            query.OrderBy(l => l.PostingDate).ThenBy(l => l.SourceReferenceId).ThenBy(l => l.AgreementId),
            Columns,
            request.Grid,
            q => q,
            cancellationToken).ConfigureAwait(false);
        return result.Page is not { } page
            ? GridResult.FromValues<RunLineDto>(result.Values!)
            : GridResult.FromPage(new GridPagedResult<RunLineDto>(mapper.Map<IReadOnlyList<RunLineDto>>(page.Items), page.Total, page.CurrentPage, page.PerPage));
    }
}
