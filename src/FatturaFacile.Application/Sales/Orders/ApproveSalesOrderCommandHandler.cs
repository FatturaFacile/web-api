// <copyright file="ApproveSalesOrderCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Academy.Missions;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using MediatR;

namespace FatturaFacile.Application.Sales.Orders;

/// <summary>
/// Handles <see cref="ApproveSalesOrderCommand"/>: only the sales managers approve (403), the order state machine must allow
/// the move to approved (422 on "status"), the approver and the time are stored and the timeline records the approval.
/// </summary>
/// <param name="orders">The order repository.</param>
/// <param name="guard">The sales manager guard.</param>
/// <param name="events">The document timeline.</param>
/// <param name="currentUser">The caller.</param>
/// <param name="clock">The clock.</param>
/// <param name="assembler">The DTO assembler.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="academy">The Academy ERP event publisher.</param>
public sealed class ApproveSalesOrderCommandHandler(
    IRepository<SalesOrder> orders,
    SalesManagerGuard guard,
    IDocumentEventRecorder events,
    ICurrentUserService currentUser,
    IDateTimeProvider clock,
    SalesOrderAssembler assembler,
    IUnitOfWork unitOfWork,
    IAcademyErpEventPublisher academy)
    : IRequestHandler<ApproveSalesOrderCommand, SalesOrderDto>
{
    /// <inheritdoc/>
    public Task<SalesOrderDto> Handle(ApproveSalesOrderCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request.Id, cancellationToken);
    }

    private async Task<SalesOrderDto> HandleCoreAsync(Guid id, CancellationToken cancellationToken)
    {
        var order = await orders.GetByIdAsync(id, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(SalesOrder), id);
        await guard.EnsureManagerAsync(cancellationToken).ConfigureAwait(false);
        SalesOrderLifecycleRules.AssertTransition(order.Status, SalesOrderStatus.Approved);
        order.Approve(currentUser.UserId, clock.UtcNow);
        await events.RecordAsync(
            DocumentTypes.SalesOrder,
            order.Id,
            "approved",
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["approved_by"] = order.ApprovedBy },
            cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        await academy.PublishAsync(
            AcademyErpEvents.SalesOrderApproved,
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["sales_order_id"] = order.Id },
            cancellationToken).ConfigureAwait(false);
        return await assembler.AssembleAsync(order, cancellationToken).ConfigureAwait(false);
    }
}
