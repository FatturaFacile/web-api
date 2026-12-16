// <copyright file="UpdateItemCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.ProductionMasterData.Common;
using FatturaFacile.Domain.Manufacturing;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ProductionMasterData.Items;

/// <summary>Changes an item.</summary>
/// <param name="items">The items.</param>
/// <param name="references">The references.</param>
/// <param name="unitOfWork">The unitOfWork.</param>
/// <param name="mapper">The mapper.</param>
public sealed class UpdateItemCommandHandler(IRepository<ManufacturingItem> items, ItemReferences references, IUnitOfWork unitOfWork, IMapper mapper)
    : IRequestHandler<UpdateItemCommand, ItemDto>
{
    /// <inheritdoc/>
    public Task<ItemDto> Handle(UpdateItemCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ItemDto> HandleCoreAsync(UpdateItemCommand request, CancellationToken cancellationToken)
    {
        var item = await items.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw MasterDataErrors.ItemNotFound();
        ItemRules.Apply(item, request);
        await references.LinkStockItemAsync(item, request.StockItemId, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<ItemDto>(item);
    }
}
