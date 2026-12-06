// <copyright file="RecordDropshipmentDeliveryCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.Fulfilment;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Procurement.Dropshipments;

/// <summary>
/// Records the delivery notice of the supplier of a dropshipment (Laravel policy "dispatch").
/// </summary>
/// <param name="access">The access to the dropshipments.</param>
/// <param name="recorder">The recorder of the delivery.</param>
/// <param name="loader">The presenter of the movements.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class RecordDropshipmentDeliveryCommandHandler(
    DropshipmentAccess access,
    DropshipDeliveryRecorder recorder,
    DropshipmentLoader loader,
    IUnitOfWork unitOfWork)
    : IRequestHandler<RecordDropshipmentDeliveryCommand, DropshipmentDto>
{
    /// <inheritdoc/>
    public Task<DropshipmentDto> Handle(RecordDropshipmentDeliveryCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<DropshipmentDto> HandleCoreAsync(RecordDropshipmentDeliveryCommand request, CancellationToken cancellationToken)
    {
        var dropship = await access.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        var order = await access.OrderOfAsync(dropship, cancellationToken).ConfigureAwait(false);
        PurchaseOrderFulfilmentGuard.RequireDispatchable(order);
        await recorder.RecordAsync(dropship, order, request.Delivery, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await loader.PresentWithMovementsAsync(dropship, cancellationToken).ConfigureAwait(false);
    }
}
