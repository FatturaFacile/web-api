// <copyright file="GetMovementQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.Beekeeping;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Beekeeping;

/// <summary>
/// Handles <see cref="GetMovementQuery"/>.
/// </summary>
/// <param name="movements">The movements.</param>
/// <param name="mapper">The mapper.</param>
public sealed class GetMovementQueryHandler(
    IRepository<NomadismMovement> movements,
    IMapper mapper)
    : IRequestHandler<GetMovementQuery, NomadismMovementDto>
{
    /// <inheritdoc/>
    public Task<NomadismMovementDto> Handle(GetMovementQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<NomadismMovementDto> HandleCoreAsync(GetMovementQuery request, CancellationToken cancellationToken)
    {
        var movement = await movements.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw BeekeepingErrors.MovementNotFound();
        return mapper.Map<NomadismMovementDto>(movement);
    }
}
