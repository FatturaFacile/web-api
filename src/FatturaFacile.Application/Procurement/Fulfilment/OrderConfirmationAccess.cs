// <copyright file="OrderConfirmationAccess.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.Common;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Procurement.Fulfilment;

/// <summary>
/// Loads the supplier confirmation a review acts on, for the tenant and the order of the route.
/// </summary>
/// <param name="confirmations">The confirmations.</param>
public sealed class OrderConfirmationAccess(IRepository<PurchaseOrderConfirmation> confirmations)
{
    /// <summary>
    /// The message of a confirmation that is not waiting for a review.
    /// </summary>
    public const string NotPendingMessage = "Only a confirmation waiting for review can be approved or rejected.";

    /// <summary>
    /// Loads a confirmation of the order that still waits for a review.
    /// </summary>
    /// <param name="order">The order of the route.</param>
    /// <param name="id">The confirmation.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The tracked confirmation.</returns>
    /// <exception cref="Domain.Exceptions.EntityNotFoundException">The confirmation does not exist for the order (404).</exception>
    /// <exception cref="Exceptions.RequestValidationException">The confirmation is not pending (422 on the review status).</exception>
    public Task<PurchaseOrderConfirmation> RequirePendingAsync(PurchaseOrder order, Guid id, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(order);
        return RequirePendingCoreAsync(order, id, cancellationToken);
    }

    private async Task<PurchaseOrderConfirmation> RequirePendingCoreAsync(PurchaseOrder order, Guid id, CancellationToken cancellationToken)
    {
        var confirmation = await confirmations.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) is { } found && found.PurchaseOrderId == order.Id
            ? found
            : throw ProcurementErrors.ConfirmationMissing();
        return confirmation.IsPending ? confirmation : throw ProcurementErrors.RuleViolation("review_status", NotPendingMessage);
    }
}
