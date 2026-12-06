// <copyright file="RecordOrderConfirmationCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.PurchaseOrders;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Procurement.Fulfilment;

/// <summary>
/// Records the confirmation of the supplier for an approved, sent or confirmed order.
/// </summary>
/// <param name="access">The order access.</param>
/// <param name="recorder">The recorder of the confirmations.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class RecordOrderConfirmationCommandHandler(
    PurchaseOrderAccess access,
    SupplierConfirmationRecorder recorder,
    IUnitOfWork unitOfWork)
    : IRequestHandler<RecordOrderConfirmationCommand, PurchaseOrderConfirmationDto>
{
    /// <inheritdoc/>
    public Task<PurchaseOrderConfirmationDto> Handle(RecordOrderConfirmationCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PurchaseOrderConfirmationDto> HandleCoreAsync(RecordOrderConfirmationCommand request, CancellationToken cancellationToken)
    {
        var order = await access.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        PurchaseOrderFulfilmentGuard.RequireConfirmable(order);
        var (confirmation, lines) = await recorder.RecordAsync(order, request.Input, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return FulfilmentPresenter.MapConfirmation(confirmation, lines);
    }
}
