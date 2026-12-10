// <copyright file="CreateAbcRunCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Inventory.Shared;
using MediatR;

namespace FatturaFacile.Application.Inventory.Abc;

/// <summary>
/// Handles <see cref="CreateAbcRunCommand"/>.
/// </summary>
/// <param name="access">The manager check.</param>
/// <param name="service">The classification service.</param>
public sealed class CreateAbcRunCommandHandler(InventoryManagerAccess access, AbcClassificationService service)
    : IRequestHandler<CreateAbcRunCommand, AbcRunDto>
{
    /// <inheritdoc/>
    public Task<AbcRunDto> Handle(CreateAbcRunCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<AbcRunDto> HandleCoreAsync(CreateAbcRunCommand command, CancellationToken cancellationToken)
    {
        await access.EnsureAsync(cancellationToken).ConfigureAwait(false);
        return await service.RunAsync(
            command.PeriodDays.Value,
            command.AShare.Value,
            command.BShare.Value,
            command.WarehouseId.Value,
            access.UserId,
            command.Apply.Value ?? true,
            cancellationToken).ConfigureAwait(false);
    }
}
