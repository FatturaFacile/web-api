// <copyright file="ListToolDocumentsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Tools;
using MediatR;

namespace FatturaFacile.Application.Tools;

/// <summary>Handles <see cref="ListToolDocumentsQuery"/>.</summary>
/// <param name="rules">The draft rules.</param>
/// <param name="grid">The grid executor.</param>
public sealed class ListToolDocumentsQueryHandler(ToolDocuments rules, IGridQuery grid)
    : IRequestHandler<ListToolDocumentsQuery, GridResult<ToolDocumentSummaryDto>>
{
    private static readonly GridColumnMap<ToolDocument> Columns = new GridColumnMap<ToolDocument>()
        .Add("id", d => d.Id)
        .Add("title", d => d.Title)
        .Add("created_at", d => d.CreatedAt)
        .Add("updated_at", d => d.UpdatedAt);

    /// <inheritdoc/>
    public Task<GridResult<ToolDocumentSummaryDto>> Handle(ListToolDocumentsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<ToolDocumentSummaryDto>> HandleCoreAsync(ListToolDocumentsQuery request, CancellationToken cancellationToken)
    {
        var ordered = rules.Own(request.Tool).OrderByDescending(d => d.CreatedAt).ThenByDescending(d => d.Id);
        var bounded = request.Grid with { PerPage = Math.Min(request.Grid.PerPage, ToolDocumentLimits.PageSize) };
        var result = await grid.ExecuteAsync(ordered, Columns, bounded, q => q, cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return GridResult.FromValues<ToolDocumentSummaryDto>(result.Values!);
        }

        var page = result.Page!;
        return GridResult.FromPage(new GridPagedResult<ToolDocumentSummaryDto>([.. page.Items.Select(rules.Summarize)], page.Total, page.CurrentPage, page.PerPage));
    }
}
