// <copyright file="GetChangeOrderQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Plm.ChangeOrders;

/// <summary>Reads a change order.</summary>
/// <param name="store">The store.</param>
/// <param name="reader">The reader.</param>
public sealed class GetChangeOrderQueryHandler(ChangeOrderStore store, ChangeOrderReader reader)
    : IRequestHandler<GetChangeOrderQuery, ChangeOrderDto>
{
    /// <inheritdoc/>
    public Task<ChangeOrderDto> Handle(GetChangeOrderQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ChangeOrderDto> HandleCoreAsync(GetChangeOrderQuery request, CancellationToken cancellationToken)
    {
        var order = await store.GetAsync(request.Id, cancellationToken).ConfigureAwait(false);
        return await reader.DescribeAsync(order, cancellationToken).ConfigureAwait(false);
    }
}
