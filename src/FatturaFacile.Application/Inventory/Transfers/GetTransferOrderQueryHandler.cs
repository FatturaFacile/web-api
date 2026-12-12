// <copyright file="GetTransferOrderQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Inventory.Transfers;

/// <summary>
/// Handles <see cref="GetTransferOrderQuery"/>.
/// </summary>
/// <param name="orders">The transfer orders.</param>
/// <param name="builder">The builder of the order resources.</param>
public sealed class GetTransferOrderQueryHandler(IRepository<TransferOrder> orders, TransferOrderDtoBuilder builder)
    : IRequestHandler<GetTransferOrderQuery, TransferOrderDto>
{
    /// <inheritdoc/>
    public Task<TransferOrderDto> Handle(GetTransferOrderQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<TransferOrderDto> HandleCoreAsync(GetTransferOrderQuery request, CancellationToken cancellationToken)
    {
        var order = await orders.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw EntityNotFoundException.For(nameof(TransferOrder), request.Id);
        return (await builder.BuildAsync([order], cancellationToken).ConfigureAwait(false))[0];
    }
}
