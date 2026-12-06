// <copyright file="ReleaseSalesOrderCreditCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Sales.Receivables;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using MediatR;

namespace FatturaFacile.Application.Sales.Orders;

/// <summary>
/// Handles <see cref="ReleaseSalesOrderCreditCommand"/> (Laravel "CustomerCreditControlService::release"): only a credit
/// manager can release, the order must be on hold with an active credit-limit hold (422 on "status" otherwise), every such hold
/// is released through <see cref="OrderHolds"/> with the notes and the order is confirmed again. The Laravel "credit_approved_by",
/// "credit_approved_at" and "credit_override_notes" columns and the audit trail are not ported (the release notes and the
/// approver are kept on the released hold); stock allocation after the release is deferred with the warehouses.
/// </summary>
/// <param name="guard">The credit manager guard.</param>
/// <param name="orders">The order repository.</param>
/// <param name="holds">The order hold repository.</param>
/// <param name="orderHolds">The order hold service.</param>
/// <param name="currentUser">The authenticated user.</param>
/// <param name="assembler">The DTO assembler.</param>
public sealed class ReleaseSalesOrderCreditCommandHandler(
    CreditManagerGuard guard,
    IRepository<SalesOrder> orders,
    IRepository<SalesOrderHold> holds,
    OrderHolds orderHolds,
    ICurrentUserService currentUser,
    SalesOrderAssembler assembler)
    : IRequestHandler<ReleaseSalesOrderCreditCommand, SalesOrderDto>
{
    /// <summary>
    /// The message of an order that is not blocked by credit.
    /// </summary>
    public const string NotCreditBlockedMessage = "The order is not blocked by credit.";

    /// <inheritdoc/>
    public Task<SalesOrderDto> Handle(ReleaseSalesOrderCreditCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<SalesOrderDto> HandleCoreAsync(ReleaseSalesOrderCreditCommand command, CancellationToken cancellationToken)
    {
        var order = await orders.GetByIdAsync(command.Id, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(SalesOrder), command.Id);
        await guard.EnsureManagerAsync(cancellationToken).ConfigureAwait(false);

        var active = await holds.ListAsync(
            h => h.SalesOrderId == order.Id && h.Status == CreditStatuses.HoldActive && h.HoldType == CreditStatuses.HoldTypeCreditLimit,
            cancellationToken).ConfigureAwait(false);
        if (!string.Equals(order.Status, SalesOrderStatus.OnHold, StringComparison.Ordinal) || active.Count == 0)
        {
            throw RequestValidationException.ForField("status", NotCreditBlockedMessage);
        }

        foreach (var hold in active)
        {
            _ = await orderHolds.ReleaseAsync(hold.Id, currentUser.UserId, command.Notes, cancellationToken).ConfigureAwait(false);
        }

        return await assembler.AssembleAsync(order, cancellationToken).ConfigureAwait(false);
    }
}
