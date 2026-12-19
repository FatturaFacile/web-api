// <copyright file="SearchDocumentsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.DocumentManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.DocumentManagement;

/// <summary>Handles <see cref="SearchDocumentsQuery"/>: the documents the caller may see that match every filter that was sent.</summary>
/// <param name="access">The access rules.</param>
/// <param name="presenter">The presenter.</param>
/// <param name="tags">The tags.</param>
/// <param name="documentTags">The tags put on documents.</param>
/// <param name="links">The links.</param>
/// <param name="gridQuery">The grid query.</param>
public sealed class SearchDocumentsQueryHandler(
    DmsAccess access,
    DmsDocumentPresenter presenter,
    IRepository<DmsTag> tags,
    IRepository<DmsDocumentTag> documentTags,
    IRepository<DmsDocumentLink> links,
    IGridQuery gridQuery)
    : IRequestHandler<SearchDocumentsQuery, GridResult<DmsDocumentDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<DmsDocumentDto>> Handle(SearchDocumentsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static IQueryable<DmsDocument> Narrow(IQueryable<DmsDocument> query, SearchDocumentsQuery request)
    {
        if (!string.IsNullOrWhiteSpace(request.Q))
        {
            var text = request.Q.Trim().ToLowerInvariant();
            query = query.Where(d => d.SearchText.ToLowerInvariant().Contains(text)
                || (d.Description ?? string.Empty).ToLowerInvariant().Contains(text)
                || (d.OcrText ?? string.Empty).ToLowerInvariant().Contains(text));
        }

        if (request.FolderId is { } folderId)
        {
            query = query.Where(d => d.FolderId == folderId);
        }

        if (request.DocumentType is { } type)
        {
            query = query.Where(d => d.DocumentType == type);
        }

        if (request.Source is { } source)
        {
            query = query.Where(d => d.Source == source);
        }

        if (request.Confidential is { } flag)
        {
            var confidential = DmsFlags.IsTrue(flag);
            query = query.Where(d => d.IsConfidential == confidential);
        }

        if (request.DateFrom is { } from)
        {
            var start = from.ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc);
            query = query.Where(d => d.CreatedAt >= start);
        }

        if (request.DateTo is { } to)
        {
            var end = to.AddDays(1).ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc);
            query = query.Where(d => d.CreatedAt < end);
        }

        // No document carries signature data yet, so each one is "none".
        return request.SignatureStatus is { } status && !string.Equals(status, DmsSignatureStatuses.None, StringComparison.Ordinal)
            ? query.Take(0)
            : query;
    }

    private async Task<GridResult<DmsDocumentDto>> HandleCoreAsync(SearchDocumentsQuery request, CancellationToken cancellationToken)
    {
        var viewer = await access.ViewerAsync(cancellationToken).ConfigureAwait(false);
        var query = Narrow(await access.VisibleDocumentsAsync(viewer, cancellationToken).ConfigureAwait(false), request);
        foreach (var name in request.Tags?.Select(t => t.Trim()).Where(t => t.Length > 0).Distinct(StringComparer.OrdinalIgnoreCase) ?? [])
        {
            var lower = name.ToLowerInvariant();
            var ids = (await tags.ListAsync(t => t.Name.ToLowerInvariant() == lower, cancellationToken).ConfigureAwait(false)).Select(t => t.Id).ToArray();
            var tagged = documentTags.Query().Where(dt => ids.Contains(dt.TagId)).Select(dt => dt.DocumentId);
            query = query.Where(d => tagged.Contains(d.Id));
        }

        if (request.LinkableType is not null || request.LinkableId is not null)
        {
            var type = request.LinkableType;
            var target = request.LinkableId;
            var linked = links.Query().Where(l => (type == null || l.LinkableType == type) && (target == null || l.LinkableId == target)).Select(l => l.DocumentId);
            query = query.Where(d => linked.Contains(d.Id));
        }

        var ordered = query.OrderByDescending(d => d.CreatedAt).ThenBy(d => d.Id);
        var result = await gridQuery.ExecuteAsync(ordered, DmsDocumentListing.Documents, request.Grid, page => page, cancellationToken).ConfigureAwait(false);
        if (result.Page is not { } page)
        {
            return result.Map(row => new DmsDocumentDto { Id = row.Id });
        }

        var presented = (await presenter.PresentAsync(page.Items, withVersions: false, cancellationToken).ConfigureAwait(false)).ToDictionary(d => d.Id);
        var rows = page.Items.ToDictionary(d => d.Id);
        return result.Map(row => presented[row.Id] with { Snippet = DmsSnippets.Build(request.Q?.Trim(), rows[row.Id].Description, rows[row.Id].OcrText, rows[row.Id].SearchText) });
    }
}
