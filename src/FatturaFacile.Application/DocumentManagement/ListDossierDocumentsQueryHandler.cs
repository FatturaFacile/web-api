// <copyright file="ListDossierDocumentsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.DocumentManagement;

/// <summary>Handles <see cref="ListDossierDocumentsQuery"/>.</summary>
/// <param name="access">The access rules.</param>
/// <param name="finder">The dossier finder.</param>
/// <param name="presenter">The presenter.</param>
/// <param name="gridQuery">The grid query.</param>
public sealed class ListDossierDocumentsQueryHandler(DmsAccess access, DmsDossierFinder finder, DmsDocumentPresenter presenter, IGridQuery gridQuery)
    : IRequestHandler<ListDossierDocumentsQuery, GridResult<DmsDocumentDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<DmsDocumentDto>> Handle(ListDossierDocumentsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<DmsDocumentDto>> HandleCoreAsync(ListDossierDocumentsQuery request, CancellationToken cancellationToken)
    {
        var viewer = await access.ViewerAsync(cancellationToken).ConfigureAwait(false);
        _ = await finder.RequireAsync(request.Type, request.Id, cancellationToken).ConfigureAwait(false);
        var query = await finder.DocumentsAsync(viewer, request.Type, request.Id, cancellationToken).ConfigureAwait(false);
        if (!string.IsNullOrWhiteSpace(request.Q))
        {
            var text = request.Q.Trim().ToLowerInvariant();
            query = query.Where(d => d.SearchText.ToLowerInvariant().Contains(text) || (d.Description != null && d.Description.ToLowerInvariant().Contains(text)));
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

        var ordered = query.OrderByDescending(d => d.CreatedAt).ThenBy(d => d.Id);
        var result = await gridQuery.ExecuteAsync(ordered, DmsDocumentListing.Documents, request.Grid, page => page, cancellationToken).ConfigureAwait(false);
        if (result.Page is not { } page)
        {
            return result.Map(row => new DmsDocumentDto { Id = row.Id });
        }

        var presented = (await presenter.PresentAsync(page.Items, withVersions: false, cancellationToken).ConfigureAwait(false)).ToDictionary(d => d.Id);
        return result.Map(row => presented[row.Id]);
    }
}
