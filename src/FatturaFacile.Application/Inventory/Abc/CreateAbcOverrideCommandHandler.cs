// <copyright file="CreateAbcOverrideCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Inventory.Shared;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Inventory.Abc;

/// <summary>
/// Handles <see cref="CreateAbcOverrideCommand"/>.
/// </summary>
/// <param name="access">The manager check.</param>
/// <param name="items">The stock items.</param>
/// <param name="service">The classification service.</param>
public sealed class CreateAbcOverrideCommandHandler(InventoryManagerAccess access, IRepository<StockItem> items, AbcClassificationService service)
    : IRequestHandler<CreateAbcOverrideCommand, AbcOverrideDto>
{
    /// <inheritdoc/>
    public Task<AbcOverrideDto> Handle(CreateAbcOverrideCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<AbcOverrideDto> HandleCoreAsync(CreateAbcOverrideCommand command, CancellationToken cancellationToken)
    {
        await access.EnsureAsync(cancellationToken).ConfigureAwait(false);
        var id = command.StockItemId.Value!.Value;
        var item = await items.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw EntityNotFoundException.For(nameof(StockItem), id);
        return await service.OverrideAsync(item, command.AbcClass.Value, command.Reason.Value!, access.UserId, cancellationToken).ConfigureAwait(false);
    }
}
