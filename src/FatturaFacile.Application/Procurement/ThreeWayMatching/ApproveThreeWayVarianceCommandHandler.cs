// <copyright file="ApproveThreeWayVarianceCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Procurement.Common;
using FatturaFacile.Application.Procurement.InvoiceMatching;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Procurement.ThreeWayMatching;

/// <summary>
/// Handles <see cref="ApproveThreeWayVarianceCommand"/> (Laravel "ThreeWayMatchingService::approveVariance"): the invoice is
/// released for payment.
/// </summary>
/// <param name="logs">The match logs.</param>
/// <param name="invoices">The supplier invoices.</param>
/// <param name="orders">The purchase orders.</param>
/// <param name="holds">The hold gateway of the supplier ledger.</param>
/// <param name="currentUser">The current user.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class ApproveThreeWayVarianceCommandHandler(
    IRepository<ThreeWayMatchLog> logs,
    IRepository<PassiveInvoice> invoices,
    IRepository<PurchaseOrder> orders,
    IInvoiceHoldGateway holds,
    ICurrentUserService currentUser,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork)
    : IRequestHandler<ApproveThreeWayVarianceCommand, ThreeWayMatchLogDto>
{
    /// <inheritdoc/>
    public Task<ThreeWayMatchLogDto> Handle(ApproveThreeWayVarianceCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ThreeWayMatchLogDto> HandleCoreAsync(ApproveThreeWayVarianceCommand request, CancellationToken cancellationToken)
    {
        var log = await logs.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(ThreeWayMatchLog), request.Id);
        if (!ThreeWayMatchStatuses.Approvable.Contains(log.MatchStatus, StringComparer.Ordinal))
        {
            throw ProcurementErrors.RuleViolation("match_status", $"A match in status {log.MatchStatus} has no variance to approve.");
        }

        log.ApproveVariance(currentUser.UserId, request.Reason!.Trim(), clock.UtcNow);
        logs.Update(log);
        var invoice = await invoices.GetByIdAsync(log.PassiveInvoiceId, cancellationToken).ConfigureAwait(false);
        if (invoice is not null)
        {
            invoice.ReleaseMatchBlock(ThreeWayMatchStatuses.OverrideApproved);
            invoices.Update(invoice);
        }

        _ = await holds.ReleaseAsync(log.PassiveInvoiceId, ThreeWayMatchStatuses.OverrideApproved, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        var order = await orders.GetByIdAsync(log.PurchaseOrderId, cancellationToken).ConfigureAwait(false);
        return ThreeWayMatchPresenter.Map(log, order?.PoNumber);
    }
}
