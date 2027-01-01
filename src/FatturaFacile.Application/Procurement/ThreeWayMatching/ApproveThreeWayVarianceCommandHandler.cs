// <copyright file="ApproveThreeWayVarianceCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Procurement.Approvals;
using FatturaFacile.Application.Procurement.Common;
using FatturaFacile.Application.Procurement.InvoiceMatching;
using FatturaFacile.Application.Workflows.Engine;
using FatturaFacile.Application.Workflows.Instances;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Procurement.ThreeWayMatching;

/// <summary>
/// Handles <see cref="ApproveThreeWayVarianceCommand"/> (Laravel "ThreeWayMatchingService::approveVariance"): the invoice is
/// released for payment. The manual override closes the discrepancy workflow that may run on the log.
/// </summary>
/// <param name="logs">The match logs.</param>
/// <param name="invoices">The supplier invoices.</param>
/// <param name="orders">The purchase orders.</param>
/// <param name="holds">The hold gateway of the supplier ledger.</param>
/// <param name="currentUser">The current user.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="voter">The running discrepancy workflow.</param>
/// <param name="closer">Closes that workflow.</param>
public sealed class ApproveThreeWayVarianceCommandHandler(
    IRepository<ThreeWayMatchLog> logs,
    IRepository<PassiveInvoice> invoices,
    IRepository<PurchaseOrder> orders,
    IInvoiceHoldGateway holds,
    ICurrentUserService currentUser,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork,
    WorkflowSubjectVoter voter,
    WorkflowInstanceCloser closer)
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

        var running = await voter.RunningAsync(ProcurementWorkflows.MatchSubject, log.Id, cancellationToken).ConfigureAwait(false);
        if (running is not null)
        {
            _ = await closer.CloseAsync(running, WorkflowAuditEvents.Cancelled, "Variance approved by hand.", cancellationToken).ConfigureAwait(false);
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
