// <copyright file="CreatePpeBatchCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.AdventureParks;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.AdventureParks.Ppe;

/// <summary>
/// Handles <see cref="CreatePpeBatchCommand"/>: the numbering continues after the highest number ever used with the prefix.
/// </summary>
/// <param name="assets">The items.</param>
/// <param name="serials">The serial codes ever used.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CreatePpeBatchCommandHandler(
    IRepository<PpeAsset> assets,
    IPpeSerialRegistry serials,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork)
    : IRequestHandler<CreatePpeBatchCommand, IReadOnlyList<PpeDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<PpeDto>> Handle(CreatePpeBatchCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<PpeDto>> HandleCoreAsync(CreatePpeBatchCommand command, CancellationToken cancellationToken)
    {
        var start = command.Prefix.Value! + "-";
        var existing = await serials.StartingWithAsync(start, cancellationToken).ConfigureAwait(false);
        var last = existing
            .Select(serial => long.TryParse(serial.AsSpan(start.Length), NumberStyles.None, CultureInfo.InvariantCulture, out var number) ? number : 0L)
            .DefaultIfEmpty(0L)
            .Max();

        var today = DateOnly.FromDateTime(clock.UtcNow);
        var created = new List<PpeDto>(command.Count.Value!.Value);
        for (var index = 1; index <= command.Count.Value.Value; index++)
        {
            var serial = start + (last + index).ToString("D6", CultureInfo.InvariantCulture);
            var asset = new PpeAsset(serial, command.Category.Value!, command.ManufacturerMaxLifespanDate.Value!.Value);
            PpeRegistrar.Apply(asset, command);
            _ = asset.SyncStatus(today);
            await assets.AddAsync(asset, cancellationToken).ConfigureAwait(false);
            created.Add(PpeDto.From(asset, today));
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return created;
    }
}
