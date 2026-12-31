// <copyright file="ListTagsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Collaboration;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Collaboration;

/// <summary>Handles <see cref="ListTagsQuery"/>.</summary>
/// <param name="tags">The tags.</param>
/// <param name="links">The links.</param>
/// <param name="grid">The grid.</param>
/// <param name="executor">The query executor.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListTagsQueryHandler(IRepository<CollabTag> tags, IRepository<CollabTaggable> links, IGridQuery grid, IQueryExecutor executor, IMapper mapper)
    : IRequestHandler<ListTagsQuery, GridResult<CollabTagDto>>
{
    private static readonly GridColumnMap<CollabTag> Columns = new GridColumnMap<CollabTag>()
        .Add("id", t => t.Id)
        .Add("name", t => t.Name)
        .Add("color", t => t.Color)
        .Add("created_at", t => t.CreatedAt);

    /// <inheritdoc/>
    public Task<GridResult<CollabTagDto>> Handle(ListTagsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    [SuppressMessage("Globalization", "CA1311:Specify a culture or use an invariant version", Justification = "The filter is translated to the lower() function of the database, not run in memory.")]
    [SuppressMessage("Usage", "MA0011:IFormatProvider is missing", Justification = "The filter is translated to the lower() function of the database, not run in memory.")]
    private static IQueryable<CollabTag> Matching(IQueryable<CollabTag> rows, string term) => rows.Where(t => t.Name.ToLower().Contains(term));

    private async Task<GridResult<CollabTagDto>> HandleCoreAsync(ListTagsQuery request, CancellationToken cancellationToken)
    {
        var rows = tags.Query();
        if (CollaborationText.NullIfBlank(request.Term) is { } term)
        {
            rows = Matching(rows, term.ToLowerInvariant());
        }

        var result = await grid.ExecuteAsync(rows.OrderBy(t => t.Name).ThenBy(t => t.Id), Columns, request.Grid, q => q, cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return GridResult.FromValues<CollabTagDto>(result.Values!);
        }

        var page = result.Page!;
        List<Guid> ids = [.. page.Items.Select(t => t.Id)];
        var counts = await executor.ToListAsync(
            links.Query().Where(l => ids.Contains(l.TagId)).GroupBy(l => l.TagId).Select(g => new { TagId = g.Key, Count = g.Count() }),
            cancellationToken).ConfigureAwait(false);
        var usage = counts.ToDictionary(c => c.TagId, c => c.Count);
        List<CollabTagDto> items = [.. page.Items.Select(t => mapper.Map<CollabTagDto>(t) with { UsageCount = usage.GetValueOrDefault(t.Id) })];
        return GridResult.FromPage(new GridPagedResult<CollabTagDto>(items, page.Total, page.CurrentPage, page.PerPage));
    }
}
