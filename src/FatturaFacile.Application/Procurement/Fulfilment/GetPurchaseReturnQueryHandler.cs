// <copyright file="GetPurchaseReturnQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Procurement.Fulfilment;

/// <summary>
/// Handles <see cref="GetPurchaseReturnQuery"/>.
/// </summary>
/// <param name="reader">The return reader.</param>
public sealed class GetPurchaseReturnQueryHandler(PurchaseReturnReader reader) : IRequestHandler<GetPurchaseReturnQuery, PurchaseReturnDto>
{
    /// <inheritdoc/>
    public Task<PurchaseReturnDto> Handle(GetPurchaseReturnQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PurchaseReturnDto> HandleCoreAsync(GetPurchaseReturnQuery request, CancellationToken cancellationToken)
    {
        var purchaseReturn = await reader.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        return await reader.PresentAsync(purchaseReturn, cancellationToken).ConfigureAwait(false);
    }
}
