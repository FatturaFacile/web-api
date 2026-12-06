// <copyright file="GetProcurementOrderQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Procurement.PurchaseOrders;

/// <summary>
/// Gets a purchase order with its supplier, lines and converted requisition lines.
/// </summary>
/// <param name="access">The order access.</param>
/// <param name="loader">The loader of the related rows.</param>
public sealed class GetProcurementOrderQueryHandler(PurchaseOrderAccess access, PurchaseOrderLoader loader)
    : IRequestHandler<GetProcurementOrderQuery, PurchaseOrderDto>
{
    /// <inheritdoc/>
    public Task<PurchaseOrderDto> Handle(GetProcurementOrderQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PurchaseOrderDto> HandleCoreAsync(GetProcurementOrderQuery request, CancellationToken cancellationToken) =>
        await loader.PresentAsync(await access.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);
}
