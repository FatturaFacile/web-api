// <copyright file="ListRetailCashMovementsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.PointOfSale;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.PointOfSale;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.FiscalRetail;

/// <summary>Reads the drawer of a session.</summary>
/// <param name="sessions">The sessions.</param>
/// <param name="figures">The shift data.</param>
public sealed class ListRetailCashMovementsQueryHandler(
    IRepository<PosSession> sessions,
    PosFigures figures) : IRequestHandler<ListRetailCashMovementsQuery, RetailCashDrawerDto>
{
    /// <inheritdoc/>
    public Task<RetailCashDrawerDto> Handle(ListRetailCashMovementsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<RetailCashDrawerDto> HandleCoreAsync(ListRetailCashMovementsQuery request, CancellationToken cancellationToken)
    {
        var session = await sessions.GetByIdAsync(request.SessionId, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(PosSession), request.SessionId);
        var data = await figures.LoadAsync(session.Id, cancellationToken).ConfigureAwait(false);
        var cash = PosFigures.Compute(session, data).Cash;
        var blind = string.Equals(session.Status, PosSessionStatuses.ClosingControl, StringComparison.Ordinal);
        return new RetailCashDrawerDto(
            [
                .. data.Movements.OrderBy(m => m.OccurredAt).ThenBy(m => m.Id)
                    .Select(m => new RetailCashMovementDto(m.Id, m.PosSessionId, RetailCashMovementTypes.FromTill(m.Type), m.Amount, m.Reason, m.UserId, m.OccurredAt)),
            ],
            new RetailDrawerSummaryDto(
                cash.OpeningCashFloat,
                cash.CashSales,
                cash.CashIn,
                cash.CashOut,
                cash.SafeDrops,
                cash.CashRefunds,
                blind ? null : cash.ExpectedClosingCash));
    }
}
