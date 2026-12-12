// <copyright file="UpdateItemProfileCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Wms.Common;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Wms;
using MediatR;

namespace FatturaFacile.Application.Wms.ItemProfiles;

/// <summary>
/// Handles <see cref="UpdateItemProfileCommand"/>.
/// </summary>
/// <param name="items">The stock items.</param>
/// <param name="profiles">The profiles.</param>
/// <param name="tenants">The tenant provider.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class UpdateItemProfileCommandHandler(IRepository<StockItem> items, IRepository<ItemLogisticsProfile> profiles, ITenantProvider tenants, IUnitOfWork unitOfWork)
    : IRequestHandler<UpdateItemProfileCommand, ItemProfileDto>
{
    /// <inheritdoc />
    public Task<ItemProfileDto> Handle(UpdateItemProfileCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ItemProfileDto> HandleCoreAsync(UpdateItemProfileCommand command, CancellationToken cancellationToken)
    {
        var item = await items.GetByIdAsync(command.StockItemId, cancellationToken).ConfigureAwait(false)
            ?? throw WmsErrors.StockItemNotFound();
        var dimensions = (command.LengthCm.Value, command.WidthCm.Value, command.HeightCm.Value);
        var stackable = command.IsStackable.Value ?? true;
        var existing = await profiles.ListAsync(p => p.StockItemId == item.Id, cancellationToken).ConfigureAwait(false);
        ItemLogisticsProfile profile;
        if (existing.Count > 0)
        {
            profile = existing[0];
            profile.Change(dimensions, stackable);
            profiles.Update(profile);
        }
        else
        {
            profile = new ItemLogisticsProfile(item.Id, dimensions, stackable);
            profile.AssignTenant(tenants.TenantId);
            await profiles.AddAsync(profile, cancellationToken).ConfigureAwait(false);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return ItemProfileReader.Present(item, profile);
    }
}
