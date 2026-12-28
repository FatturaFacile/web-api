// <copyright file="ListSavedQueriesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.BusinessIntelligence;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.BusinessIntelligence;

/// <summary>Lists the saved queries the caller can open.</summary>
/// <param name="queries">The saved queries.</param>
/// <param name="access">The access rules.</param>
/// <param name="presenter">The presenter.</param>
/// <param name="gridQuery">The grid query.</param>
public sealed class ListSavedQueriesQueryHandler(
    IRepository<BiSavedQuery> queries,
    BiAccess access,
    SavedQueryPresenter presenter,
    IGridQuery gridQuery)
    : IRequestHandler<ListSavedQueriesQuery, GridResult<SavedQueryDto>>
{
    private static readonly GridColumnMap<BiSavedQuery> Columns = new GridColumnMap<BiSavedQuery>()
        .Add("name", q => q.Name)
        .Add("description", q => q.Description)
        .Add("dataset", q => q.Dataset)
        .Add("visibility", q => q.Visibility);

    /// <inheritdoc />
    public Task<GridResult<SavedQueryDto>> Handle(ListSavedQueriesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    [SuppressMessage("Performance", "CA1862:Use the 'StringComparison' method overloads", Justification = "Translated to SQL: StringComparison cannot be.")]
    [SuppressMessage("Globalization", "CA1304:Specify CultureInfo", Justification = "Translated to SQL LOWER.")]
    [SuppressMessage("Globalization", "CA1311:Specify a culture or use an invariant version", Justification = "Translated to SQL LOWER.")]
    [SuppressMessage("Globalization", "MA0011:IFormatProvider is missing", Justification = "Translated to SQL LOWER.")]
    private async Task<GridResult<SavedQueryDto>> HandleCoreAsync(ListSavedQueriesQuery request, CancellationToken cancellationToken)
    {
        var source = access.Visible(queries.Query(), BiVocabulary.SavedQueryResource);
        if (!string.IsNullOrWhiteSpace(request.Dataset))
        {
            var dataset = request.Dataset.Trim();
            source = source.Where(q => q.Dataset == dataset);
        }

        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var needle = request.Search.Trim().ToLowerInvariant();
            source = source.Where(q => q.Name.ToLower().Contains(needle));
        }

        var ordered = source.OrderBy(q => q.Name).ThenBy(q => q.Id);
        var result = await gridQuery.ExecuteAsync(ordered, Columns, request.Grid, q => q, cancellationToken).ConfigureAwait(false);
        var presented = await presenter.PresentAsync(result.Page?.Items ?? [], cancellationToken).ConfigureAwait(false);
        var byId = presented.ToDictionary(q => q.Id);
        return result.Map(q => byId[q.Id]);
    }
}
