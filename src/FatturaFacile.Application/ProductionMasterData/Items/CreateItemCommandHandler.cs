// <copyright file="CreateItemCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.Manufacturing;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ProductionMasterData.Items;

/// <summary>Creates an item.</summary>
/// <param name="items">The items.</param>
/// <param name="references">The references.</param>
/// <param name="unitOfWork">The unitOfWork.</param>
/// <param name="mapper">The mapper.</param>
public sealed class CreateItemCommandHandler(IRepository<ManufacturingItem> items, ItemReferences references, IUnitOfWork unitOfWork, IMapper mapper)
    : IRequestHandler<CreateItemCommand, ItemDto>
{
    /// <inheritdoc/>
    public Task<ItemDto> Handle(CreateItemCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ItemDto> HandleCoreAsync(CreateItemCommand request, CancellationToken cancellationToken)
    {
        var item = new ManufacturingItem { ItemCode = request.ItemCode.Value! };
        ItemRules.Apply(item, request);
        await references.LinkStockItemAsync(item, request.StockItemId, cancellationToken).ConfigureAwait(false);
        await items.AddAsync(item, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<ItemDto>(item);
    }
}
