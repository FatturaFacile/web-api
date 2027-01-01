// <copyright file="SubmitSupplierInvoiceApprovalCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Procurement.Approvals;
using FatturaFacile.Application.Workflows.Engine;
using FatturaFacile.Application.Workflows.Instances;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Procurement.SupplierInvoiceApprovals;

/// <summary>
/// Handles <see cref="SubmitSupplierInvoiceApprovalCommand"/> (Laravel "PassiveInvoiceApprovalService::submit"): an invoice
/// with matrix levels goes to "in_approval", its approval workflow starts and its payment waits for the decision; an invoice
/// below every threshold clears at once. An approval that no step can move any more is replaced.
/// </summary>
/// <param name="invoices">The supplier invoices.</param>
/// <param name="planner">The approval planner.</param>
/// <param name="approvals">Starts the approval workflow.</param>
/// <param name="voter">The running approval.</param>
/// <param name="closer">Closes a stalled approval.</param>
/// <param name="outcomes">What follows a closed approval.</param>
/// <param name="reader">Reads the approval back.</param>
/// <param name="currentUser">The current user.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class SubmitSupplierInvoiceApprovalCommandHandler(
    IRepository<PassiveInvoice> invoices,
    InvoiceApprovalPlanner planner,
    ProcurementApprovalStarter approvals,
    WorkflowSubjectVoter voter,
    WorkflowInstanceCloser closer,
    WorkflowOutcomeDispatcher outcomes,
    SupplierInvoiceApprovalReader reader,
    ICurrentUserService currentUser,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork)
    : IRequestHandler<SubmitSupplierInvoiceApprovalCommand, SupplierInvoiceApprovalDto>
{
    private static readonly string[] Submittable =
    [
        PassiveInvoiceStatuses.ApprovalPending,
        PassiveInvoiceStatuses.ApprovalRejected,
        PassiveInvoiceStatuses.ApprovalInApproval,
    ];

    /// <inheritdoc/>
    public Task<SupplierInvoiceApprovalDto> Handle(SubmitSupplierInvoiceApprovalCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<SupplierInvoiceApprovalDto> HandleCoreAsync(SubmitSupplierInvoiceApprovalCommand request, CancellationToken cancellationToken)
    {
        var invoice = await invoices.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(PassiveInvoice), request.Id);
        if (!Submittable.Contains(invoice.ApprovalStatus, StringComparer.Ordinal))
        {
            throw new ConflictException($"This invoice is {invoice.ApprovalStatus}: nothing to submit.");
        }

        await CloseStalledAsync(invoice, cancellationToken).ConfigureAwait(false);
        var costCenter = request.CostCenterId ?? invoice.CostCenterId;
        var levels = await planner.PlanAsync(invoice, costCenter, cancellationToken).ConfigureAwait(false);
        if (levels.Count == 0)
        {
            invoice.ClearApproval(costCenter, currentUser.UserId, clock.UtcNow);
        }
        else
        {
            var submitter = currentUser.UserId ?? throw new UnauthenticatedException();
            var definition = await approvals.PrepareInvoiceAsync(levels, submitter, cancellationToken).ConfigureAwait(false);
            invoice.StartApproval(costCenter, submitter);
            await approvals.StartAsync(definition, invoice, submitter, cancellationToken).ConfigureAwait(false);
        }

        invoices.Update(invoice);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        await outcomes.CompleteAsync(cancellationToken).ConfigureAwait(false);
        return await reader.ReadAsync(invoice, cancellationToken).ConfigureAwait(false);
    }

    private async Task CloseStalledAsync(PassiveInvoice invoice, CancellationToken cancellationToken)
    {
        var running = await voter.RunningAsync(ProcurementWorkflows.InvoiceSubject, invoice.Id, cancellationToken).ConfigureAwait(false);
        if (running is null)
        {
            return;
        }

        if (await voter.IsWaitingAsync(running, cancellationToken).ConfigureAwait(false))
        {
            throw new ConflictException("An approval is already running for this document.");
        }

        _ = await closer.CloseAsync(running, WorkflowAuditEvents.Cancelled, "Every step ran out of time: resubmitted.", cancellationToken).ConfigureAwait(false);
    }
}
