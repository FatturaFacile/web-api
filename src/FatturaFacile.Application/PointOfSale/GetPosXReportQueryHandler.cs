// <copyright file="GetPosXReportQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.PointOfSale;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.PointOfSale;

/// <summary>Handles <see cref="GetPosXReportQuery"/>.</summary>
/// <param name="sessions">The shifts.</param>
/// <param name="figures">The figures.</param>
/// <param name="clock">The clock.</param>
public sealed class GetPosXReportQueryHandler(IRepository<PosSession> sessions, PosFigures figures, IDateTimeProvider clock) : IRequestHandler<GetPosXReportQuery, PosXReportDto>
{
    /// <inheritdoc/>
    public Task<PosXReportDto> Handle(GetPosXReportQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PosXReportDto> HandleCoreAsync(GetPosXReportQuery request, CancellationToken cancellationToken)
    {
        var session = await sessions.GetByIdAsync(request.SessionId, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(PosSession), request.SessionId);
        var totals = PosFigures.Compute(session, await figures.LoadAsync(session.Id, cancellationToken).ConfigureAwait(false));
        // While the drawer is being counted the cashier never sees what it should hold.
        var blind = request.Blind || string.Equals(session.Status, PosSessionStatuses.ClosingControl, StringComparison.Ordinal);
        return new PosXReportDto
        {
            OrdersCount = totals.OrdersCount,
            InvoicedOrdersCount = totals.InvoicedOrdersCount,
            ParkedOrdersCount = totals.ParkedOrdersCount,
            GrossTotal = totals.GrossTotal,
            NetTotal = totals.NetTotal,
            VatTotal = totals.VatTotal,
            RoundingTotal = totals.RoundingTotal,
            ByTender = totals.ByTender,
            VatBreakdown = totals.VatBreakdown,
            Cash = blind ? totals.Cash with { ExpectedClosingCash = null } : totals.Cash,
            GeneratedAt = clock.UtcNow,
            Session = new PosSessionSummaryDto(session.Id, session.PosTerminalId, session.UserId, session.OpenedAt, session.Status),
        };
    }
}
