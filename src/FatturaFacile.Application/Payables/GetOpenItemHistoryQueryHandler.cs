// <copyright file="GetOpenItemHistoryQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Payables;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Payables;

/// <summary>
/// Lists the audit history of an open item, after refreshing the item from its received document (Laravel
/// "OpenItemService::history").
/// </summary>
/// <param name="reader">The item reader.</param>
/// <param name="events">The audit history of the items.</param>
/// <param name="unitOfWork">The unit of work, which saves the refreshed balance.</param>
public sealed class GetOpenItemHistoryQueryHandler(
    PayableItemReader reader,
    IRepository<PayableOpenItemEvent> events,
    IUnitOfWork unitOfWork)
    : IRequestHandler<GetOpenItemHistoryQuery, IReadOnlyList<OpenItemEventDto>>
{
    /// <inheritdoc />
    public Task<IReadOnlyList<OpenItemEventDto>> Handle(GetOpenItemHistoryQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<OpenItemEventDto>> HandleCoreAsync(GetOpenItemHistoryQuery request, CancellationToken cancellationToken)
    {
        var item = await reader.FindItemAsync(request.ItemId, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        var itemId = item.Id;
        var history = await events.ListAsync(e => e.OpenItemId == itemId, cancellationToken).ConfigureAwait(false);
        return [.. history.OrderBy(e => e.OccurredAt).ThenBy(e => e.Id).Select(OpenItemPresenter.MapEvent)];
    }
}
