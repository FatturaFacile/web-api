// <copyright file="ApproveCustomerReturnCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Returns.Common;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Returns;
using MediatR;

namespace FatturaFacile.Application.Returns.CustomerReturns;

/// <summary>
/// Handles <see cref="ApproveCustomerReturnCommand"/> (Laravel "CustomerReturnService::approve"): only a requested return can be
/// approved, by an approver of the returns.
/// </summary>
/// <param name="reader">The customer return reader.</param>
/// <param name="customerReturns">The customer returns.</param>
/// <param name="warehouses">The warehouses.</param>
/// <param name="access">The approvers of the returns.</param>
/// <param name="currentUser">The user of the request.</param>
/// <param name="clock">The clock.</param>
/// <param name="events">The document events.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class ApproveCustomerReturnCommandHandler(
    CustomerReturnReader reader,
    IRepository<CustomerReturn> customerReturns,
    IRepository<Warehouse> warehouses,
    ReturnsApprovalAccess access,
    ICurrentUserService currentUser,
    IDateTimeProvider clock,
    IDocumentEventRecorder events,
    IUnitOfWork unitOfWork) : IRequestHandler<ApproveCustomerReturnCommand, CustomerReturnDto>
{
    /// <inheritdoc/>
    public Task<CustomerReturnDto> Handle(ApproveCustomerReturnCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CustomerReturnDto> HandleCoreAsync(ApproveCustomerReturnCommand command, CancellationToken cancellationToken)
    {
        await access.EnsureApproverAsync(cancellationToken).ConfigureAwait(false);
        var customerReturn = await reader.RequireAsync(command.Id, cancellationToken).ConfigureAwait(false);
        if (!string.Equals(customerReturn.Status, CustomerReturnStatuses.Requested, StringComparison.Ordinal))
        {
            throw ReturnsErrors.Transition(customerReturn.Status, CustomerReturnStatuses.Approved);
        }

        var warehouseId = command.WarehouseId.Value;
        if (warehouseId is { } id && !await warehouses.AnyAsync(w => w.Id == id, cancellationToken).ConfigureAwait(false))
        {
            throw ReturnsErrors.NoWarehouse();
        }

        customerReturn.Approve(clock.UtcNow, currentUser.UserId, warehouseId);
        customerReturns.Update(customerReturn);
        await events.RecordAsync(CreateCustomerReturnCommandHandler.EventType, customerReturn.Id, "customer_return_approved", payload: null, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await reader.ShowAsync(customerReturn, cancellationToken).ConfigureAwait(false);
    }
}
