// <copyright file="ApproveOrderConfirmationCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Procurement.PurchaseOrders;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Procurement.Fulfilment;

/// <summary>
/// Approves a pending confirmation (Laravel "SupplierConfirmationService::approve"): its quantities and promised dates reach the order and, when asked, the confirmed prices replace the order prices.
/// </summary>
/// <param name="access">The order access.</param>
/// <param name="confirmations">The access to the confirmations.</param>
/// <param name="confirmationLines">The lines of the confirmations.</param>
/// <param name="applier">The application of a confirmation to the order.</param>
/// <param name="reader">The presenter of the confirmations.</param>
/// <param name="currentUser">The current user.</param>
/// <param name="clock">The clock.</param>
/// <param name="journal">The event log of the purchase orders.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class ApproveOrderConfirmationCommandHandler(
    PurchaseOrderAccess access,
    OrderConfirmationAccess confirmations,
    IRepository<PurchaseOrderConfirmationLine> confirmationLines,
    OrderConfirmationApplier applier,
    OrderConfirmationReader reader,
    ICurrentUserService currentUser,
    IDateTimeProvider clock,
    PurchaseOrderJournal journal,
    IUnitOfWork unitOfWork)
    : IRequestHandler<ApproveOrderConfirmationCommand, PurchaseOrderConfirmationDto>
{
    /// <inheritdoc/>
    public Task<PurchaseOrderConfirmationDto> Handle(ApproveOrderConfirmationCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PurchaseOrderConfirmationDto> HandleCoreAsync(ApproveOrderConfirmationCommand request, CancellationToken cancellationToken)
    {
        var order = await access.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        PurchaseOrderFulfilmentGuard.RequireReviewable(order);
        var confirmation = await confirmations.RequirePendingAsync(order, request.ConfirmationId, cancellationToken).ConfigureAwait(false);
        var statusBefore = order.Status;
        confirmation.Approve(currentUser.UserId, clock.UtcNow, request.Notes, request.ApplyPrice);
        var lines = await confirmationLines.ListAsync(l => l.PurchaseOrderConfirmationId == confirmation.Id, cancellationToken).ConfigureAwait(false);
        await applier.ApplyAsync(order, confirmation, lines, request.ApplyPrice, statusBefore, cancellationToken).ConfigureAwait(false);
        var payload = new Dictionary<string, object?>(StringComparer.Ordinal) { ["confirmation_number"] = confirmation.ConfirmationNumber, ["price_applied"] = request.ApplyPrice };
        await journal.RecordAsync(order.Id, "confirmation_approved", payload, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return (await reader.PresentAsync([confirmation], cancellationToken).ConfigureAwait(false))[0];
    }
}
