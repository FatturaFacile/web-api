// <copyright file="ClassifyAbcCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Inventory.Shared;
using MediatR;

namespace FatturaFacile.Application.Inventory.Abc;

/// <summary>
/// Handles <see cref="ClassifyAbcCommand"/>.
/// </summary>
/// <param name="access">The manager check.</param>
/// <param name="service">The classification service.</param>
public sealed class ClassifyAbcCommandHandler(InventoryManagerAccess access, AbcClassificationService service)
    : IRequestHandler<ClassifyAbcCommand, IReadOnlyList<AbcRow>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<AbcRow>> Handle(ClassifyAbcCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<AbcRow>> HandleCoreAsync(ClassifyAbcCommand command, CancellationToken cancellationToken)
    {
        await access.EnsureAsync(cancellationToken).ConfigureAwait(false);
        return await service.ClassifyAsync(
            command.PeriodDays.Value ?? 0,
            command.AShare.Value ?? ClassifyAbcCommand.DefaultAShare,
            command.BShare.Value ?? ClassifyAbcCommand.DefaultBShare,
            persist: true,
            warehouseId: null,
            cancellationToken).ConfigureAwait(false);
    }
}
