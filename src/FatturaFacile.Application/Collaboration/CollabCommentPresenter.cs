// <copyright file="CollabCommentPresenter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.Collaboration;

namespace FatturaFacile.Application.Collaboration;

/// <summary>Completes comments with their author and the rights of the member.</summary>
/// <param name="members">The members.</param>
/// <param name="mapper">The mapper.</param>
public sealed class CollabCommentPresenter(CollaborationMembers members, IMapper mapper)
{
    /// <summary>Presents comments.</summary>
    /// <param name="rows">The comments.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The views, in the same order.</returns>
    public Task<IReadOnlyList<CollabCommentDto>> PresentAsync(IReadOnlyList<CollabComment> rows, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(rows);
        return PresentCoreAsync(rows, cancellationToken);
    }

    private CollabCommentDto Present(CollabComment row, Guid userId, bool manager, IReadOnlyDictionary<Guid, string> names)
    {
        var mine = row.UserId == userId;
        var view = mapper.Map<CollabCommentDto>(row);
        return view with
        {
            Author = new CollaborationPersonDto(row.UserId, names.GetValueOrDefault(row.UserId)),
            CanEdit = mine,
            CanDelete = mine || manager,
        };
    }

    private async Task<IReadOnlyList<CollabCommentDto>> PresentCoreAsync(IReadOnlyList<CollabComment> rows, CancellationToken cancellationToken)
    {
        if (rows.Count == 0)
        {
            return [];
        }

        var userId = members.CurrentUserId();
        var manager = await members.IsManagerAsync(cancellationToken).ConfigureAwait(false);
        var names = await members.NamesAsync([.. rows.Select(r => r.UserId).Distinct()], cancellationToken).ConfigureAwait(false);
        return [.. rows.Select(row => Present(row, userId, manager, names))];
    }
}
