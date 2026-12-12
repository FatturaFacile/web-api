// <copyright file="ListSafetySheetDeliveriesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Inventory.SafetySheets;

/// <summary>
/// Handles <see cref="ListSafetySheetDeliveriesQuery"/>: the records of the delivery note, oldest first, with their revisions.
/// </summary>
/// <param name="deliveries">The delivery records.</param>
/// <param name="versions">The sheet revisions.</param>
public sealed class ListSafetySheetDeliveriesQueryHandler(IRepository<SafetyDataSheetDelivery> deliveries, IRepository<SafetyDataSheetVersion> versions)
    : IRequestHandler<ListSafetySheetDeliveriesQuery, IReadOnlyList<SafetyDataSheetDeliveryDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<SafetyDataSheetDeliveryDto>> Handle(ListSafetySheetDeliveriesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<SafetyDataSheetDeliveryDto>> HandleCoreAsync(ListSafetySheetDeliveriesQuery query, CancellationToken cancellationToken)
    {
        var noteId = query.DeliveryNoteId;
        var rows = (await deliveries.ListAsync(d => d.DeliveryNoteId == noteId, cancellationToken).ConfigureAwait(false))
            .OrderBy(d => d.CreatedAt)
            .ThenBy(d => d.Id)
            .ToList();
        var versionIds = rows.ConvertAll(d => d.SafetyDataSheetVersionId);
        var found = (await versions.ListAsync(v => versionIds.Contains(v.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(v => v.Id);
        return [.. rows.Select(d => SafetyDataSheetDeliveryDto.From(d, found.GetValueOrDefault(d.SafetyDataSheetVersionId)))];
    }
}
