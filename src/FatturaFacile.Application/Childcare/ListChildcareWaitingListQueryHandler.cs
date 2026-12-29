// <copyright file="ListChildcareWaitingListQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Childcare;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Childcare;

/// <summary>Handles <see cref="ListChildcareWaitingListQuery"/>.</summary>
/// <param name="gate">The areas of the module.</param>
/// <param name="children">The children.</param>
/// <param name="presenter">The record presenter.</param>
public sealed class ListChildcareWaitingListQueryHandler(
    ChildcareAccessGate gate,
    IRepository<ChildcareChild> children,
    ChildcareChildPresenter presenter)
    : IRequestHandler<ListChildcareWaitingListQuery, IReadOnlyList<ChildcareChildDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<ChildcareChildDto>> Handle(ListChildcareWaitingListQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(cancellationToken);
    }

    private async Task<IReadOnlyList<ChildcareChildDto>> HandleCoreAsync(CancellationToken cancellationToken)
    {
        await gate.RequireRecordsAsync(cancellationToken).ConfigureAwait(false);
        var waiting = await children.ListAsync(c => c.Status == ChildcareChildStatuses.Waiting, cancellationToken).ConfigureAwait(false);
        var records = await presenter.PresentAsync([.. waiting.OrderBy(c => c.EnrolledOn).ThenBy(c => c.CreatedAt).ThenBy(c => c.Id)], cancellationToken).ConfigureAwait(false);
        return [.. records.Select((record, index) => record with { Position = index + 1 })];
    }
}
