// <copyright file="ListRecordCommentsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Collaboration;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Collaboration;

/// <summary>Handles <see cref="ListRecordCommentsQuery"/>.</summary>
/// <param name="records">The record types.</param>
/// <param name="comments">The comments.</param>
/// <param name="presenter">The presenter.</param>
/// <param name="grid">The grid engine.</param>
public sealed class ListRecordCommentsQueryHandler(CollaborationRecords records, IRepository<CollabComment> comments, CollabCommentPresenter presenter, IGridQuery grid)
    : IRequestHandler<ListRecordCommentsQuery, GridResult<CollabCommentDto>>
{
    private static readonly GridColumnMap<CollabComment> Columns = new GridColumnMap<CollabComment>()
        .Add("id", c => c.Id)
        .Add("user_id", c => c.UserId)
        .Add("created_at", c => c.CreatedAt)
        .Add("edited_at", c => c.EditedAt);

    /// <inheritdoc/>
    public Task<GridResult<CollabCommentDto>> Handle(ListRecordCommentsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<CollabCommentDto>> HandleCoreAsync(ListRecordCommentsQuery request, CancellationToken cancellationToken)
    {
        var (source, record) = await records.RequireAsync(request.RecordType, request.RecordId, cancellationToken).ConfigureAwait(false);
        var key = source.Key;
        var recordId = record.Id;
        var rows = comments.Query()
            .Where(c => c.CommentableType == key && c.CommentableId == recordId)
            .OrderByDescending(c => c.CreatedAt)
            .ThenByDescending(c => c.Id);
        var result = await grid.ExecuteAsync(rows, Columns, request.Grid, q => q, cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return GridResult.FromValues<CollabCommentDto>(result.Values!);
        }

        var page = result.Page!;
        var items = await presenter.PresentAsync([.. page.Items], cancellationToken).ConfigureAwait(false);
        return GridResult.FromPage(new GridPagedResult<CollabCommentDto>(items, page.Total, page.CurrentPage, page.PerPage));
    }
}
