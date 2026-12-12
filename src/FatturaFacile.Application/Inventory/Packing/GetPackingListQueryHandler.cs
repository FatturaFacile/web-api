// <copyright file="GetPackingListQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Inventory.Packing;

/// <summary>
/// Handles <see cref="GetPackingListQuery"/>.
/// </summary>
/// <param name="packingLists">The packing lists.</param>
/// <param name="dtos">The DTO builder.</param>
public sealed class GetPackingListQueryHandler(IRepository<StockPackingList> packingLists, PackingListDtoBuilder dtos)
    : IRequestHandler<GetPackingListQuery, PackingListDto>
{
    /// <inheritdoc/>
    public Task<PackingListDto> Handle(GetPackingListQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PackingListDto> HandleCoreAsync(GetPackingListQuery request, CancellationToken cancellationToken)
    {
        var packing = await packingLists.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw EntityNotFoundException.For(nameof(StockPackingList), request.Id);
        return await dtos.BuildAsync(packing, cancellationToken).ConfigureAwait(false);
    }
}
