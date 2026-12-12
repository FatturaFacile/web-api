// <copyright file="DeleteItemProfileCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Wms.Common;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Wms;
using MediatR;

namespace FatturaFacile.Application.Wms.ItemProfiles;

/// <summary>
/// Handles <see cref="DeleteItemProfileCommand"/>.
/// </summary>
/// <param name="items">The stock items.</param>
/// <param name="profiles">The profiles.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DeleteItemProfileCommandHandler(IRepository<StockItem> items, IRepository<ItemLogisticsProfile> profiles, IUnitOfWork unitOfWork)
    : IRequestHandler<DeleteItemProfileCommand, Unit>
{
    /// <inheritdoc />
    public Task<Unit> Handle(DeleteItemProfileCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<Unit> HandleCoreAsync(DeleteItemProfileCommand command, CancellationToken cancellationToken)
    {
        if (!await items.AnyAsync(i => i.Id == command.StockItemId, cancellationToken).ConfigureAwait(false))
        {
            throw WmsErrors.StockItemNotFound();
        }

        foreach (var profile in await profiles.ListAsync(p => p.StockItemId == command.StockItemId, cancellationToken).ConfigureAwait(false))
        {
            profiles.Remove(profile);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return Unit.Value;
    }
}
