// <copyright file="GetStockPickListQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Inventory.Picking;

/// <summary>
/// Handles <see cref="GetStockPickListQuery"/>.
/// </summary>
/// <param name="lists">The pick lists.</param>
/// <param name="dtos">The DTO builder.</param>
public sealed class GetStockPickListQueryHandler(IRepository<StockPickList> lists, StockPickListDtoBuilder dtos)
    : IRequestHandler<GetStockPickListQuery, StockPickListDto>
{
    /// <inheritdoc/>
    public Task<StockPickListDto> Handle(GetStockPickListQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<StockPickListDto> HandleCoreAsync(GetStockPickListQuery request, CancellationToken cancellationToken)
    {
        var list = await lists.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw EntityNotFoundException.For(nameof(StockPickList), request.Id);
        return (await dtos.BuildAsync([list], cancellationToken).ConfigureAwait(false))[0];
    }
}
