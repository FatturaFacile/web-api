// <copyright file="ListChildcareNotesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Childcare;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Childcare;

/// <summary>Lists the notes.</summary>
/// <param name="gate">The access gate.</param>
/// <param name="notes">The notes.</param>
/// <param name="children">The children.</param>
/// <param name="presenter">The note presenter.</param>
/// <param name="grid">The grid query.</param>
public sealed class ListChildcareNotesQueryHandler(
    ChildcareAccessGate gate,
    IRepository<ChildcareNote> notes,
    IRepository<ChildcareChild> children,
    ChildcareNotePresenter presenter,
    IGridQuery grid)
    : IRequestHandler<ListChildcareNotesQuery, GridResult<ChildcareNoteDto>>
{
    private static readonly GridColumnMap<ChildcareNote> Columns = new GridColumnMap<ChildcareNote>()
        .Add("child_id", x => x.ChildId)
        .Add("date", x => x.Date)
        .Add("category", x => x.Category)
        .Add("visible_to_family", x => x.VisibleToFamily)
        .Add("author_id", x => x.AuthorId)
        .Add("created_at", x => x.CreatedAt);

    /// <inheritdoc/>
    public Task<GridResult<ChildcareNoteDto>> Handle(ListChildcareNotesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<ChildcareNoteDto>> HandleCoreAsync(ListChildcareNotesQuery request, CancellationToken cancellationToken)
    {
        await gate.RequireCareAsync(cancellationToken).ConfigureAwait(false);
        var source = notes.Query();
        if (request.ChildId is { } childId)
        {
            if (!await children.AnyAsync(c => c.Id == childId, cancellationToken).ConfigureAwait(false))
            {
                throw ChildcareErrors.UnknownReference("child_id");
            }

            source = source.Where(n => n.ChildId == childId);
        }

        if (request.Date is { } day)
        {
            source = source.Where(n => n.Date == day);
        }

        var result = await grid
            .ExecuteAsync(source.OrderByDescending(n => n.CreatedAt).ThenByDescending(n => n.Id), Columns, request.Grid, page => page, cancellationToken)
            .ConfigureAwait(false);
        var records = (await presenter.PresentAsync([.. result.Page?.Items ?? []], cancellationToken).ConfigureAwait(false)).ToDictionary(n => n.Id);
        return result.Map(n => records[n.Id]);
    }
}
