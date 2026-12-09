// <copyright file="UpdatePpeCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.AdventureParks.Ppe;

/// <summary>
/// Handles <see cref="UpdatePpeCommand"/>.
/// </summary>
/// <param name="lookup">Finds the item.</param>
/// <param name="registrar">Writes the fields.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class UpdatePpeCommandHandler(PpeLookup lookup, PpeRegistrar registrar, IDateTimeProvider clock, IUnitOfWork unitOfWork)
    : IRequestHandler<UpdatePpeCommand, PpeDto>
{
    /// <inheritdoc/>
    public Task<PpeDto> Handle(UpdatePpeCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PpeDto> HandleCoreAsync(UpdatePpeCommand command, CancellationToken cancellationToken)
    {
        var asset = await lookup.RequireAsync(command.Id, cancellationToken).ConfigureAwait(false);
        if (command.SerialCode.Value is { } serial)
        {
            await registrar.EnsureSerialFreeAsync(serial, asset.Id, cancellationToken).ConfigureAwait(false);
            asset.SerialCode = serial;
        }

        PpeRegistrar.Apply(asset, command);
        var today = DateOnly.FromDateTime(clock.UtcNow);
        _ = asset.SyncStatus(today);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return PpeDto.From(asset, today);
    }
}
