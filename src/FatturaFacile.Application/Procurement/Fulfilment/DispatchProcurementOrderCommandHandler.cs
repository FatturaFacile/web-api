// <copyright file="DispatchProcurementOrderCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Procurement.Common;
using FatturaFacile.Application.Procurement.PurchaseOrders;
using FatturaFacile.Application.SupplierMaster;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Procurement.Fulfilment;

/// <summary>
/// Transmits an order to the supplier (Laravel "PurchaseOrderDispatchService::dispatch"): the first transmission of an approved order moves it to sent, later ones only add a log entry.
/// </summary>
/// <param name="access">The order access.</param>
/// <param name="dispatches">The transmissions.</param>
/// <param name="currentUser">The current user.</param>
/// <param name="tenants">The tenant provider.</param>
/// <param name="clock">The clock.</param>
/// <param name="journal">The event log of the purchase orders.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="compliance">The supplier compliance gate.</param>
public sealed class DispatchProcurementOrderCommandHandler(
    PurchaseOrderAccess access,
    IRepository<PurchaseOrderDispatch> dispatches,
    ICurrentUserService currentUser,
    ITenantProvider tenants,
    IDateTimeProvider clock,
    PurchaseOrderJournal journal,
    IUnitOfWork unitOfWork,
    SupplierPurchaseGate compliance)
    : IRequestHandler<DispatchProcurementOrderCommand, PurchaseOrderDispatchDto>
{
    /// <inheritdoc/>
    public Task<PurchaseOrderDispatchDto> Handle(DispatchProcurementOrderCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PurchaseOrderDispatchDto> HandleCoreAsync(DispatchProcurementOrderCommand request, CancellationToken cancellationToken)
    {
        var order = await access.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        PurchaseOrderFulfilmentGuard.RequireDispatchable(order);
        var channel = request.Input.Channel!;
        var recipient = ProcurementInputs.Text(request.Input.Recipient);
        if (!string.Equals(channel, PurchaseOrderDispatchChannels.Pdf, StringComparison.Ordinal) && recipient is null)
        {
            throw ProcurementErrors.RuleViolation("recipient", "A recipient (email address or network identifier) is required for this channel.");
        }

        await compliance.EnsureAsync(order.SupplierId, SupplierMasterRules.IssueStage, order.Id, cancellationToken).ConfigureAwait(false);
        var statusBefore = order.Status;
        var now = clock.UtcNow;
        if (string.Equals(statusBefore, PurchaseOrderStatus.Approved, StringComparison.Ordinal))
        {
            PurchaseOrderGuard.RequireTransition(order, PurchaseOrderStatus.Sent);
            order.MarkSent(now);
        }

        var reference = PurchaseOrderReferences.Dispatch(channel, order.PoNumber ?? order.OrderNumber);
        var dispatch = new PurchaseOrderDispatch(order.Id, channel, reference, now);
        dispatch.AssignTenant(tenants.TenantId);
        dispatch.Describe(recipient, currentUser.UserId, JsonSerializer.Serialize(new Dictionary<string, string>(StringComparer.Ordinal) { ["po_status"] = order.Status }));
        await dispatches.AddAsync(dispatch, cancellationToken).ConfigureAwait(false);
        order.RecordDispatch(channel);
        var payload = new Dictionary<string, object?>(StringComparer.Ordinal) { ["status"] = statusBefore, ["channel"] = channel, ["reference"] = reference };
        await journal.RecordAsync(order.Id, "dispatched", payload, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return FulfilmentPresenter.MapDispatch(dispatch);
    }
}
