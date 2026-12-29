// <copyright file="ChildcareNotePresenter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Domain.Childcare;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Childcare;

/// <summary>Turns stored notes into their records, opening the text and the name of the child.</summary>
/// <param name="children">The children.</param>
/// <param name="protector">The field protection.</param>
public sealed class ChildcareNotePresenter(IRepository<ChildcareChild> children, ISecretProtector protector)
{
    /// <summary>Presents notes in their order.</summary>
    /// <param name="notes">The notes.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The records.</returns>
    public Task<IReadOnlyList<ChildcareNoteDto>> PresentAsync(IReadOnlyList<ChildcareNote> notes, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(notes);
        return PresentCoreAsync(notes, cancellationToken);
    }

    private async Task<IReadOnlyList<ChildcareNoteDto>> PresentCoreAsync(IReadOnlyList<ChildcareNote> notes, CancellationToken cancellationToken)
    {
        var ids = notes.Select(n => n.ChildId).Distinct().ToList();
        var names = (await children.ListAsync(c => ids.Contains(c.Id), cancellationToken).ConfigureAwait(false))
            .ToDictionary(c => c.Id, c => $"{protector.Unprotect(c.FirstNameProtected)} {protector.Unprotect(c.LastNameProtected)}".Trim());
        return
        [
            .. notes.Select(n => new ChildcareNoteDto(
                n.Id,
                n.ChildId,
                names.GetValueOrDefault(n.ChildId),
                n.Date,
                n.Category,
                protector.Unprotect(n.BodyProtected),
                n.VisibleToFamily,
                n.AuthorId,
                n.CreatedAt,
                n.UpdatedAt)),
        ];
    }
}
