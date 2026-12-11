// <copyright file="ApproveRmaCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Returns.Common;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Returns;
using MediatR;

namespace FatturaFacile.Application.Returns.Rmas;

/// <summary>
/// Handles <see cref="ApproveRmaCommand"/> (Laravel "RmaService::approve"): only a requested return can be approved, by an approver
/// of the returns.
/// </summary>
/// <param name="reader">The return reader.</param>
/// <param name="rmas">The return authorisations.</param>
/// <param name="warehouses">The warehouses.</param>
/// <param name="access">The approvers of the returns.</param>
/// <param name="currentUser">The user of the request.</param>
/// <param name="clock">The clock.</param>
/// <param name="events">The document events.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class ApproveRmaCommandHandler(
    RmaReader reader,
    IRepository<Rma> rmas,
    IRepository<Warehouse> warehouses,
    ReturnsApprovalAccess access,
    ICurrentUserService currentUser,
    IDateTimeProvider clock,
    IDocumentEventRecorder events,
    IUnitOfWork unitOfWork) : IRequestHandler<ApproveRmaCommand, RmaDto>
{
    /// <inheritdoc/>
    public Task<RmaDto> Handle(ApproveRmaCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<RmaDto> HandleCoreAsync(ApproveRmaCommand command, CancellationToken cancellationToken)
    {
        await access.EnsureApproverAsync(cancellationToken).ConfigureAwait(false);
        var rma = await reader.RequireAsync(command.Id, cancellationToken).ConfigureAwait(false);
        if (!RmaStatuses.CanMove(rma.Status, RmaStatuses.Approved))
        {
            throw ReturnsErrors.Transition(rma.Status, RmaStatuses.Approved);
        }

        var warehouseId = command.WarehouseId.Value;
        if (warehouseId is { } id && !await warehouses.AnyAsync(w => w.Id == id, cancellationToken).ConfigureAwait(false))
        {
            throw ReturnsErrors.NoWarehouse();
        }

        rma.Approve(clock.UtcNow, currentUser.UserId, warehouseId);
        rmas.Update(rma);
        await events.RecordAsync(CreateRmaCommandHandler.EventType, rma.Id, "rma_approved", payload: null, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await reader.ShowAsync(rma, cancellationToken).ConfigureAwait(false);
    }
}
