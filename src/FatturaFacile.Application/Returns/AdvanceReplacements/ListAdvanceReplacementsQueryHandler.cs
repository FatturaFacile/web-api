// <copyright file="ListAdvanceReplacementsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Returns;
using MediatR;

namespace FatturaFacile.Application.Returns.AdvanceReplacements;

/// <summary>
/// Handles <see cref="ListAdvanceReplacementsQuery"/>: the advance replacements of the company, the latest shipment first.
/// </summary>
/// <param name="replacements">The advance replacements.</param>
/// <param name="gridQuery">The grid query.</param>
/// <param name="assembler">The assembler of the views.</param>
public sealed class ListAdvanceReplacementsQueryHandler(IRepository<AdvanceReplacement> replacements, IGridQuery gridQuery, AdvanceReplacementAssembler assembler)
    : IRequestHandler<ListAdvanceReplacementsQuery, GridResult<AdvanceReplacementDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<AdvanceReplacementDto>> Handle(ListAdvanceReplacementsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<AdvanceReplacementDto>> HandleCoreAsync(ListAdvanceReplacementsQuery request, CancellationToken cancellationToken)
    {
        var source = replacements.Query();
        if (!string.IsNullOrWhiteSpace(request.Status))
        {
            var status = request.Status.Trim();
            source = source.Where(r => r.Status == status);
        }

        var ordered = source.OrderByDescending(r => r.ShippedOn).ThenByDescending(r => r.ReplacementNumber).ThenBy(r => r.Id);
        var result = await gridQuery.ExecuteAsync(ordered, AdvanceReplacementGridColumns.Map, request.Grid, query => query, cancellationToken).ConfigureAwait(false);
        if (result.Values is { } values)
        {
            return GridResult.FromValues<AdvanceReplacementDto>(values);
        }

        var page = result.Page!;
        var built = await assembler.BuildAsync([.. page.Items], cancellationToken).ConfigureAwait(false);
        return GridResult.FromPage(new GridPagedResult<AdvanceReplacementDto>([.. built], page.Total, page.CurrentPage, page.PerPage));
    }
}
