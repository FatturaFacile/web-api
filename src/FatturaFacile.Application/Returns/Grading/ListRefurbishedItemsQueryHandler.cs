// <copyright file="ListRefurbishedItemsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Returns;
using MediatR;

namespace FatturaFacile.Application.Returns.Grading;

/// <summary>
/// Handles <see cref="ListRefurbishedItemsQuery"/>: the refurbished and B-stock items of the company, the newest first.
/// </summary>
/// <param name="items">The refurbished items.</param>
/// <param name="gridQuery">The grid query.</param>
/// <param name="assembler">The assembler of the views.</param>
public sealed class ListRefurbishedItemsQueryHandler(IRepository<RefurbishedItem> items, IGridQuery gridQuery, GradingAssembler assembler)
    : IRequestHandler<ListRefurbishedItemsQuery, GridResult<RefurbishedItemDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<RefurbishedItemDto>> Handle(ListRefurbishedItemsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<RefurbishedItemDto>> HandleCoreAsync(ListRefurbishedItemsQuery request, CancellationToken cancellationToken)
    {
        var source = items.Query();
        if (!string.IsNullOrWhiteSpace(request.Grade))
        {
            var grade = request.Grade.Trim();
            source = source.Where(i => i.Grade == grade);
        }

        var ordered = source.OrderByDescending(i => i.CreatedAt).ThenByDescending(i => i.RefurbishedSku).ThenBy(i => i.Id);
        var result = await gridQuery.ExecuteAsync(ordered, GradingGridColumns.Items, request.Grid, query => query, cancellationToken).ConfigureAwait(false);
        if (result.Values is { } values)
        {
            return GridResult.FromValues<RefurbishedItemDto>(values);
        }

        var page = result.Page!;
        var built = await assembler.BuildItemsAsync([.. page.Items], cancellationToken).ConfigureAwait(false);
        return GridResult.FromPage(new GridPagedResult<RefurbishedItemDto>([.. built], page.Total, page.CurrentPage, page.PerPage));
    }
}
