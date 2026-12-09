// <copyright file="CreatePpeCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.AdventureParks;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.AdventureParks.Ppe;

/// <summary>
/// Handles <see cref="CreatePpeCommand"/>.
/// </summary>
/// <param name="assets">The items.</param>
/// <param name="registrar">Writes the fields.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CreatePpeCommandHandler(IRepository<PpeAsset> assets, PpeRegistrar registrar, IDateTimeProvider clock, IUnitOfWork unitOfWork)
    : IRequestHandler<CreatePpeCommand, PpeDto>
{
    /// <inheritdoc/>
    public Task<PpeDto> Handle(CreatePpeCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PpeDto> HandleCoreAsync(CreatePpeCommand command, CancellationToken cancellationToken)
    {
        var serial = command.SerialCode.Value!;
        await registrar.EnsureSerialFreeAsync(serial, ignoreId: null, cancellationToken).ConfigureAwait(false);

        var asset = new PpeAsset(serial, command.Category.Value!, command.ManufacturerMaxLifespanDate.Value!.Value);
        PpeRegistrar.Apply(asset, command);
        var today = DateOnly.FromDateTime(clock.UtcNow);
        _ = asset.SyncStatus(today);

        await assets.AddAsync(asset, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return PpeDto.From(asset, today);
    }
}
