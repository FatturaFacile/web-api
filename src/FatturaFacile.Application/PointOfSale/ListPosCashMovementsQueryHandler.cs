// <copyright file="ListPosCashMovementsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.PointOfSale;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.PointOfSale;

/// <summary>Handles <see cref="ListPosCashMovementsQuery"/>.</summary>
/// <param name="sessions">The shifts.</param>
/// <param name="movements">The movements.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListPosCashMovementsQueryHandler(IRepository<PosSession> sessions, IRepository<PosCashMovement> movements, IMapper mapper) : IRequestHandler<ListPosCashMovementsQuery, IReadOnlyList<PosCashMovementDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<PosCashMovementDto>> Handle(ListPosCashMovementsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<PosCashMovementDto>> HandleCoreAsync(ListPosCashMovementsQuery request, CancellationToken cancellationToken)
    {
        if (!await sessions.AnyAsync(s => s.Id == request.SessionId, cancellationToken).ConfigureAwait(false))
        {
            throw EntityNotFoundException.For(nameof(PosSession), request.SessionId);
        }

        var rows = await movements.ListAsync(m => m.PosSessionId == request.SessionId, cancellationToken).ConfigureAwait(false);
        return [.. rows.OrderBy(m => m.OccurredAt).ThenBy(m => m.Id).Select(mapper.Map<PosCashMovementDto>)];
    }
}
