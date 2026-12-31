// <copyright file="GetCurrentPosSessionQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.PointOfSale;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.PointOfSale;

/// <summary>Handles <see cref="GetCurrentPosSessionQuery"/>.</summary>
/// <param name="sessions">The shifts.</param>
/// <param name="presenter">The presenter.</param>
public sealed class GetCurrentPosSessionQueryHandler(IRepository<PosSession> sessions, PosPresenter presenter) : IRequestHandler<GetCurrentPosSessionQuery, PosSessionDto?>
{
    /// <inheritdoc/>
    public Task<PosSessionDto?> Handle(GetCurrentPosSessionQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PosSessionDto?> HandleCoreAsync(GetCurrentPosSessionQuery request, CancellationToken cancellationToken)
    {
        var rows = await sessions.ListAsync(
            s => s.PosTerminalId == request.PosTerminalId && (s.Status == PosSessionStatuses.Open || s.Status == PosSessionStatuses.ClosingControl),
            cancellationToken).ConfigureAwait(false);
        var session = rows.OrderByDescending(s => s.OpenedAt).FirstOrDefault();
        return session is null ? null : await presenter.SessionAsync(session, cancellationToken).ConfigureAwait(false);
    }
}
