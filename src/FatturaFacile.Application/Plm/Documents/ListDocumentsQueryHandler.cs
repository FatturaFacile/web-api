// <copyright file="ListDocumentsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Plm;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Plm.Documents;

/// <summary>Lists the documents.</summary>
/// <param name="documents">The documents.</param>
/// <param name="reader">The reader.</param>
/// <param name="gridQuery">The grid.</param>
public sealed class ListDocumentsQueryHandler(IRepository<TechnicalDocument> documents, DocumentReader reader, IGridQuery gridQuery)
    : IRequestHandler<ListDocumentsQuery, GridResult<DocumentDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<DocumentDto>> Handle(ListDocumentsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    [SuppressMessage("Globalization", "CA1304:Specify CultureInfo", Justification = "The expression is translated to SQL LOWER() by EF Core.")]
    [SuppressMessage("Globalization", "CA1311:Specify a culture or use an invariant version", Justification = "The expression is translated to SQL LOWER() by EF Core.")]
    [SuppressMessage("Performance", "CA1862:Use the 'StringComparison' method overloads", Justification = "The expression is translated to SQL by EF Core.")]
    [SuppressMessage("Usage", "MA0011:IFormatProvider is missing", Justification = "The expression is translated to SQL LOWER() by EF Core.")]
    [SuppressMessage("Usage", "MA0001:StringComparison is missing", Justification = "The expression is translated to SQL by EF Core.")]
    private static IQueryable<TechnicalDocument> Search(IQueryable<TechnicalDocument> query, string term) =>
        query.Where(d => d.Code.ToLower().Contains(term) || d.Title.ToLower().Contains(term));

    private async Task<GridResult<DocumentDto>> HandleCoreAsync(ListDocumentsQuery request, CancellationToken cancellationToken)
    {
        var selection = documents.Query();
        if (Guid.TryParse(request.MfgItemId, out var itemId))
        {
            selection = selection.Where(d => d.ItemId == itemId);
        }

        if (Guid.TryParse(request.RevisionId, out var revisionId))
        {
            selection = selection.Where(d => d.RevisionId == revisionId);
        }

        if (!string.IsNullOrEmpty(request.Category))
        {
            selection = selection.Where(d => d.Category == request.Category);
        }

        if (!string.IsNullOrEmpty(request.Status))
        {
            selection = selection.Where(d => d.Status == request.Status);
        }

        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            selection = Search(selection, request.Search.Trim().ToLowerInvariant());
        }

        var ordered = selection.OrderBy(d => d.Code).ThenBy(d => d.Id);
        var result = await gridQuery.ExecuteAsync(ordered, DocumentListing.Columns, request.Grid, page => page, cancellationToken).ConfigureAwait(false);
        if (result.Page is not { } page)
        {
            return result.Map(_ => new DocumentDto());
        }

        var described = await reader.DescribeAllAsync([.. page.Items], cancellationToken).ConfigureAwait(false);
        var byId = described.ToDictionary(d => d.Id);
        return result.Map(d => byId[d.Id]);
    }
}
