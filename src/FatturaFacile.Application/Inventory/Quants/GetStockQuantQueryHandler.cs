// <copyright file="GetStockQuantQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Inventory.Quants;

/// <summary>
/// Handles <see cref="GetStockQuantQuery"/>.
/// </summary>
/// <param name="quants">The stock records.</param>
/// <param name="dtos">The DTO builder.</param>
public sealed class GetStockQuantQueryHandler(IRepository<StockQuant> quants, StockQuantDtoBuilder dtos)
    : IRequestHandler<GetStockQuantQuery, StockQuantDto>
{
    /// <inheritdoc/>
    public Task<StockQuantDto> Handle(GetStockQuantQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<StockQuantDto> HandleCoreAsync(GetStockQuantQuery request, CancellationToken cancellationToken)
    {
        var quant = await quants.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw EntityNotFoundException.For(nameof(StockQuant), request.Id);
        return (await dtos.BuildAsync([quant], cancellationToken).ConfigureAwait(false))[0];
    }
}
