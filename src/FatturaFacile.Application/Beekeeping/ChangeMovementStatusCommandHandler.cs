// <copyright file="ChangeMovementStatusCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Beekeeping;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Beekeeping;

/// <summary>
/// Handles <see cref="ChangeMovementStatusCommand"/>.
/// </summary>
/// <param name="movements">The movements.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ChangeMovementStatusCommandHandler(
    IRepository<NomadismMovement> movements,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork,
    IMapper mapper)
    : IRequestHandler<ChangeMovementStatusCommand, NomadismMovementDto>
{
    /// <inheritdoc/>
    public Task<NomadismMovementDto> Handle(ChangeMovementStatusCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static bool CanMove(string from, string to)
    {
        string[] next = from switch
        {
            "planned" => ["in_transit", "cancelled"],
            "in_transit" => ["completed", "cancelled"],
            _ => [],
        };
        return next.Contains(to, StringComparer.Ordinal);
    }

    private async Task<NomadismMovementDto> HandleCoreAsync(ChangeMovementStatusCommand request, CancellationToken cancellationToken)
    {
        var movement = await movements.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw BeekeepingErrors.MovementNotFound();
        var status = request.Status!;
        if (!CanMove(movement.Status, status))
        {
            throw BeekeepingErrors.MovementInvalidTransition();
        }

        movement.Status = status;
        if (string.Equals(status, "completed", StringComparison.Ordinal))
        {
            movement.ArrivalDate = request.ArrivalDate ?? DateOnly.FromDateTime(clock.UtcNow);
        }

        movements.Update(movement);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<NomadismMovementDto>(movement);
    }
}
