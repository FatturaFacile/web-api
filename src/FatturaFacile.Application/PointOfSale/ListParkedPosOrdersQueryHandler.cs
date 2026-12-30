// <copyright file="ListParkedPosOrdersQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.PointOfSale;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.PointOfSale;

/// <summary>Handles <see cref="ListParkedPosOrdersQuery"/>.</summary>
/// <param name="sessions">The shifts.</param>
/// <param name="orders">The orders.</param>
/// <param name="presenter">The presenter.</param>
public sealed class ListParkedPosOrdersQueryHandler(IRepository<PosSession> sessions, IRepository<PosOrder> orders, PosOrderPresenter presenter) : IRequestHandler<ListParkedPosOrdersQuery, IReadOnlyList<PosOrderDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<PosOrderDto>> Handle(ListParkedPosOrdersQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<PosOrderDto>> HandleCoreAsync(ListParkedPosOrdersQuery request, CancellationToken cancellationToken)
    {
        _ = await sessions.GetByIdAsync(request.SessionId, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(PosSession), request.SessionId);
        var rows = await orders.ListAsync(o => o.PosSessionId == request.SessionId && o.Status == PosOrderStatuses.Parked, cancellationToken).ConfigureAwait(false);
        return await presenter.PresentAsync([.. rows.OrderBy(o => o.Id)], cancellationToken).ConfigureAwait(false);
    }
}
