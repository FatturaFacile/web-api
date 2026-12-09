// <copyright file="ListSuggestionsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.AiCognitive;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.AiCognitive.Suggestions;

/// <summary>
/// Handles <see cref="ListSuggestionsQuery"/> (Laravel "GetAiWorkbenchQueueHandler"): the most urgent first, then the newest.
/// </summary>
/// <param name="suggestions">The suggestions.</param>
/// <param name="gridQuery">The grid engine.</param>
/// <param name="executor">The query executor.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListSuggestionsQueryHandler(IRepository<CognitiveSuggestion> suggestions, IGridQuery gridQuery, IQueryExecutor executor, IMapper mapper)
    : IRequestHandler<ListSuggestionsQuery, SuggestionPage>
{
    /// <inheritdoc/>
    public Task<SuggestionPage> Handle(ListSuggestionsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<SuggestionPage> HandleCoreAsync(ListSuggestionsQuery request, CancellationToken cancellationToken)
    {
        string[] open = [.. SuggestionStatuses.Open];
        var selection = suggestions.Query();
        selection = request.Status is null ? selection.Where(s => open.Contains(s.Status)) : selection.Where(s => s.Status == request.Status);
        if (request.Kind is not null)
        {
            selection = selection.Where(s => s.Kind == request.Kind);
        }

        if (request.Priority is not null)
        {
            selection = selection.Where(s => s.Priority == request.Priority);
        }

        var ordered = selection
            .OrderBy(s => s.Priority == SuggestionPriorities.High ? 0 : s.Priority == SuggestionPriorities.Normal ? 1 : 2)
            .ThenByDescending(s => s.CreatedAt)
            .ThenBy(s => s.Id);
        var result = await gridQuery
            .ExecuteAsync(ordered, SuggestionListing.Columns, request.Grid, rows => rows, cancellationToken)
            .ConfigureAwait(false);
        var counts = await executor
            .ToListAsync(suggestions.Query().Where(s => open.Contains(s.Status)).GroupBy(s => s.Kind).Select(g => new KindCount(g.Key, g.Count())), cancellationToken)
            .ConfigureAwait(false);
        return new SuggestionPage(
            Present(result),
            counts.OrderBy(c => c.Kind, StringComparer.Ordinal).ToDictionary(c => c.Kind, c => c.Total, StringComparer.Ordinal));
    }

    private GridResult<SuggestionDto> Present(GridResult<CognitiveSuggestion> result)
    {
        if (result.Values is { } values)
        {
            return GridResult.FromValues<SuggestionDto>(values);
        }

        var page = result.Page!;
        var items = page.Items.Select(mapper.Map<SuggestionDto>).ToList();
        return GridResult.FromPage(new GridPagedResult<SuggestionDto>(items, page.Total, page.CurrentPage, page.PerPage));
    }

    private sealed record KindCount(string Kind, int Total);
}
