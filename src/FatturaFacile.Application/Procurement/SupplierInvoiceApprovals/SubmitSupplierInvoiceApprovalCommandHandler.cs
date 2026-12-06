// <copyright file="SubmitSupplierInvoiceApprovalCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Procurement.SupplierInvoiceApprovals;

/// <summary>
/// Handles <see cref="SubmitSupplierInvoiceApprovalCommand"/> (Laravel "PassiveInvoiceApprovalService::submit"). There is no
/// workflow engine: an invoice with a planned approval goes to "in_approval" and its payment waits; an invoice below every
/// threshold clears at once.
/// </summary>
/// <param name="invoices">The supplier invoices.</param>
/// <param name="planner">The approval planner.</param>
/// <param name="currentUser">The current user.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class SubmitSupplierInvoiceApprovalCommandHandler(
    IRepository<PassiveInvoice> invoices,
    InvoiceApprovalPlanner planner,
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

        var costCenter = request.CostCenterId ?? invoice.CostCenterId;
        var steps = await planner.PlanAsync(invoice, costCenter, cancellationToken).ConfigureAwait(false);
        if (steps.Count == 0)
        {
            invoice.ClearApproval(costCenter, currentUser.UserId, clock.UtcNow);
        }
        else
        {
            invoice.StartApproval(costCenter, currentUser.UserId);
        }

        invoices.Update(invoice);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return SupplierInvoiceApprovalPresenter.Map(invoice, steps);
    }
}
