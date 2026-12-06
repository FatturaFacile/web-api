// <copyright file="RejectOrderConfirmationCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Procurement.PurchaseOrders;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Procurement.Fulfilment;

/// <summary>
/// Rejects a pending confirmation (Laravel "SupplierConfirmationService::reject"): the order keeps its dates and prices. The notification of the buyer is not ported (see the README).
/// </summary>
/// <param name="access">The order access.</param>
/// <param name="confirmations">The access to the confirmations.</param>
/// <param name="reader">The presenter of the confirmations.</param>
/// <param name="currentUser">The current user.</param>
/// <param name="clock">The clock.</param>
/// <param name="journal">The event log of the purchase orders.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class RejectOrderConfirmationCommandHandler(
    PurchaseOrderAccess access,
    OrderConfirmationAccess confirmations,
    OrderConfirmationReader reader,
    ICurrentUserService currentUser,
    IDateTimeProvider clock,
    PurchaseOrderJournal journal,
    IUnitOfWork unitOfWork)
    : IRequestHandler<RejectOrderConfirmationCommand, PurchaseOrderConfirmationDto>
{
    /// <inheritdoc/>
    public Task<PurchaseOrderConfirmationDto> Handle(RejectOrderConfirmationCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PurchaseOrderConfirmationDto> HandleCoreAsync(RejectOrderConfirmationCommand request, CancellationToken cancellationToken)
    {
        var order = await access.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        PurchaseOrderFulfilmentGuard.RequireReviewable(order);
        var confirmation = await confirmations.RequirePendingAsync(order, request.ConfirmationId, cancellationToken).ConfigureAwait(false);
        confirmation.Reject(currentUser.UserId, clock.UtcNow, request.Reason!.Trim());
        var payload = new Dictionary<string, object?>(StringComparer.Ordinal) { ["confirmation_number"] = confirmation.ConfirmationNumber, ["reason"] = confirmation.RejectionReason };
        await journal.RecordAsync(order.Id, "confirmation_rejected", payload, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return (await reader.PresentAsync([confirmation], cancellationToken).ConfigureAwait(false))[0];
    }
}
