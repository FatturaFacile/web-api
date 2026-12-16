// <copyright file="GetItemQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.ProductionMasterData.Common;
using FatturaFacile.Domain.Manufacturing;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ProductionMasterData.Items;

/// <summary>Reads an item.</summary>
/// <param name="items">The items.</param>
/// <param name="mapper">The mapper.</param>
public sealed class GetItemQueryHandler(IRepository<ManufacturingItem> items, IMapper mapper)
    : IRequestHandler<GetItemQuery, ItemDto>
{
    /// <inheritdoc/>
    public Task<ItemDto> Handle(GetItemQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ItemDto> HandleCoreAsync(GetItemQuery request, CancellationToken cancellationToken)
    {
        var item = await items.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw MasterDataErrors.ItemNotFound();
        return mapper.Map<ItemDto>(item);
    }
}
