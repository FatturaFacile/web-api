// <copyright file="RunQuarantineCheckCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Inventory.Shared;
using MediatR;

namespace FatturaFacile.Application.Inventory.ShelfLife;

/// <summary>
/// Handles <see cref="RunQuarantineCheckCommand"/> (the legacy "ShelfLifeController::runQuarantineCheck").
/// </summary>
/// <param name="access">The check of the manager role.</param>
/// <param name="sweeper">The sweeper of the expired lots.</param>
/// <param name="clock">The clock.</param>
public sealed class RunQuarantineCheckCommandHandler(InventoryManagerAccess access, ExpiredLotQuarantineSweeper sweeper, IDateTimeProvider clock)
    : IRequestHandler<RunQuarantineCheckCommand, QuarantineSweepDto>
{
    /// <inheritdoc/>
    public Task<QuarantineSweepDto> Handle(RunQuarantineCheckCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<QuarantineSweepDto> HandleCoreAsync(RunQuarantineCheckCommand request, CancellationToken cancellationToken)
    {
        if (!await access.IsManagerAsync(cancellationToken).ConfigureAwait(false))
        {
            throw InventoryErrors.NotManager();
        }

        var asOf = request.AsOfDate.Value ?? DateOnly.FromDateTime(clock.UtcNow);
        return await sweeper.SweepAsync(asOf, cancellationToken).ConfigureAwait(false);
    }
}
