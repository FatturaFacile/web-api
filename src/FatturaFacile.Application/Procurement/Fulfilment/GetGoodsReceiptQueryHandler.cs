// <copyright file="GetGoodsReceiptQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Procurement.Fulfilment;

/// <summary>
/// Handles <see cref="GetGoodsReceiptQuery"/>.
/// </summary>
/// <param name="reader">The receipt reader.</param>
public sealed class GetGoodsReceiptQueryHandler(PurchaseReceiptReader reader) : IRequestHandler<GetGoodsReceiptQuery, PurchaseReceiptDto>
{
    /// <inheritdoc/>
    public Task<PurchaseReceiptDto> Handle(GetGoodsReceiptQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PurchaseReceiptDto> HandleCoreAsync(GetGoodsReceiptQuery request, CancellationToken cancellationToken)
    {
        var receipt = await reader.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        return await reader.PresentAsync(receipt, cancellationToken).ConfigureAwait(false);
    }
}
