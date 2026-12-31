// <copyright file="ListMovementsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.Beekeeping;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Beekeeping;

/// <summary>
/// Handles <see cref="ListMovementsQuery"/>.
/// </summary>
/// <param name="movements">The movements.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListMovementsQueryHandler(
    IRepository<NomadismMovement> movements,
    IMapper mapper)
    : IRequestHandler<ListMovementsQuery, IReadOnlyList<NomadismMovementDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<NomadismMovementDto>> Handle(ListMovementsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(cancellationToken);
    }

    private async Task<IReadOnlyList<NomadismMovementDto>> HandleCoreAsync(CancellationToken cancellationToken)
    {
        var rows = await movements.ListAsync(cancellationToken: cancellationToken).ConfigureAwait(false);
        return mapper.Map<List<NomadismMovementDto>>(rows.OrderByDescending(m => m.DepartureDate).ThenByDescending(m => m.DocumentNumber, StringComparer.Ordinal));
    }
}
