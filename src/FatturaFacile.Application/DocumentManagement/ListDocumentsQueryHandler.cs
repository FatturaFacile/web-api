// <copyright file="ListDocumentsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.DocumentManagement;

/// <summary>Handles <see cref="ListDocumentsQuery"/>.</summary>
/// <param name="access">The access rules.</param>
/// <param name="presenter">The presenter.</param>
/// <param name="gridQuery">The grid query.</param>
/// <param name="clock">The clock.</param>
public sealed class ListDocumentsQueryHandler(DmsAccess access, DmsDocumentPresenter presenter, IGridQuery gridQuery, IDateTimeProvider clock)
    : IRequestHandler<ListDocumentsQuery, GridResult<DmsDocumentDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<DmsDocumentDto>> Handle(ListDocumentsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<DmsDocumentDto>> HandleCoreAsync(ListDocumentsQuery request, CancellationToken cancellationToken)
    {
        var viewer = await access.ViewerAsync(cancellationToken).ConfigureAwait(false);
        var query = await access.VisibleDocumentsAsync(viewer, cancellationToken).ConfigureAwait(false);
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

        if (request.Status is { } status)
        {
            query = query.Where(d => d.Status == status);
        }

        if (request.MetadataKey is { } key)
        {
            var token = request.MetadataValue is { } value
                ? $"{JsonSerializer.Serialize(key)}:{JsonSerializer.Serialize(value)}"
                : $"{JsonSerializer.Serialize(key)}:";
            query = query.Where(d => d.MetadataJson.Contains(token));
        }

        if (request.CheckedOut is { } flag)
        {
            var now = clock.UtcNow;
            query = DmsFlags.IsTrue(flag)
                ? query.Where(d => d.CheckedOutBy != null && (d.LockExpiresAt == null || d.LockExpiresAt > now))
                : query.Where(d => d.CheckedOutBy == null || (d.LockExpiresAt != null && d.LockExpiresAt <= now));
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
