// <copyright file="GetSupplierInvoiceApprovalQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Procurement.SupplierInvoiceApprovals;

/// <summary>
/// Handles <see cref="GetSupplierInvoiceApprovalQuery"/>.
/// </summary>
/// <param name="invoices">The supplier invoices.</param>
/// <param name="planner">The approval planner.</param>
public sealed class GetSupplierInvoiceApprovalQueryHandler(IRepository<PassiveInvoice> invoices, InvoiceApprovalPlanner planner)
    : IRequestHandler<GetSupplierInvoiceApprovalQuery, SupplierInvoiceApprovalDto>
{
    /// <inheritdoc/>
    public Task<SupplierInvoiceApprovalDto> Handle(GetSupplierInvoiceApprovalQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<SupplierInvoiceApprovalDto> HandleCoreAsync(GetSupplierInvoiceApprovalQuery request, CancellationToken cancellationToken)
    {
        var invoice = await invoices.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(PassiveInvoice), request.Id);
        var running = string.Equals(invoice.ApprovalStatus, PassiveInvoiceStatuses.ApprovalInApproval, StringComparison.Ordinal);
        var steps = running ? await planner.PlanAsync(invoice, invoice.CostCenterId, cancellationToken).ConfigureAwait(false) : [];
        return SupplierInvoiceApprovalPresenter.Map(invoice, steps);
    }
}
