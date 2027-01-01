// <copyright file="DecideSupplierInvoiceApprovalCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Procurement.Approvals;
using FatturaFacile.Application.Workflows.Engine;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Procurement.SupplierInvoiceApprovals;

/// <summary>
/// Handles <see cref="DecideSupplierInvoiceApprovalCommand"/>. Only the approver of a pending step decides, never the
/// submitter; the payment is released when the last level approves.
/// </summary>
/// <param name="invoices">The supplier invoices.</param>
/// <param name="voter">The running approval.</param>
/// <param name="reader">Reads the approval back.</param>
/// <param name="currentUser">The current user.</param>
public sealed class DecideSupplierInvoiceApprovalCommandHandler(
    IRepository<PassiveInvoice> invoices,
    WorkflowSubjectVoter voter,
    SupplierInvoiceApprovalReader reader,
    ICurrentUserService currentUser)
    : IRequestHandler<DecideSupplierInvoiceApprovalCommand, SupplierInvoiceApprovalDto>
{
    /// <inheritdoc/>
    public Task<SupplierInvoiceApprovalDto> Handle(DecideSupplierInvoiceApprovalCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<SupplierInvoiceApprovalDto> HandleCoreAsync(DecideSupplierInvoiceApprovalCommand request, CancellationToken cancellationToken)
    {
        var user = currentUser.UserId ?? throw new UnauthenticatedException();
        var invoice = await invoices.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(PassiveInvoice), request.Id);
        var running = await voter.RunningAsync(ProcurementWorkflows.InvoiceSubject, invoice.Id, cancellationToken).ConfigureAwait(false);
        if (running is null || invoice.ApprovalWorkflowInstanceId != running.Id)
        {
            throw new ConflictException("No approval is running for this invoice: submit it for approval first.");
        }

        await voter.VoteAsync(running, user, request.Approve, request.Comment, cancellationToken).ConfigureAwait(false);
        return await reader.ReadAsync(invoice, cancellationToken).ConfigureAwait(false);
    }
}
