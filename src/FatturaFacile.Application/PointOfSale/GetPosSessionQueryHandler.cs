// <copyright file="GetPosSessionQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.PointOfSale;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.PointOfSale;

/// <summary>Handles <see cref="GetPosSessionQuery"/>.</summary>
/// <param name="sessions">The shifts.</param>
/// <param name="presenter">The presenter.</param>
public sealed class GetPosSessionQueryHandler(IRepository<PosSession> sessions, PosPresenter presenter) : IRequestHandler<GetPosSessionQuery, PosSessionDto>
{
    /// <inheritdoc/>
    public Task<PosSessionDto> Handle(GetPosSessionQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PosSessionDto> HandleCoreAsync(GetPosSessionQuery request, CancellationToken cancellationToken)
    {
        var session = await sessions.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(PosSession), request.Id);
        return await presenter.SessionAsync(session, cancellationToken).ConfigureAwait(false);
    }
}
