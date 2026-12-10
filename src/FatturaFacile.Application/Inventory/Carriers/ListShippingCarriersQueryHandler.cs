// <copyright file="ListShippingCarriersQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Inventory.Carriers;

/// <summary>
/// Handles <see cref="ListShippingCarriersQuery"/>.
/// </summary>
/// <param name="carriers">The carriers.</param>
/// <param name="vault">The credential vault.</param>
public sealed class ListShippingCarriersQueryHandler(IRepository<ShippingCarrier> carriers, CarrierCredentialVault vault)
    : IRequestHandler<ListShippingCarriersQuery, IReadOnlyList<ShippingCarrierDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<ShippingCarrierDto>> Handle(ListShippingCarriersQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(cancellationToken);
    }

    private async Task<IReadOnlyList<ShippingCarrierDto>> HandleCoreAsync(CancellationToken cancellationToken)
    {
        var rows = await carriers.ListAsync(predicate: null, cancellationToken).ConfigureAwait(false);
        return [.. rows.OrderBy(c => c.Code, StringComparer.Ordinal).Select(c => ShippingCarrierDto.From(c, vault.Open(c.CredentialsProtected)))];
    }
}
