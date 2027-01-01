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
/// <param name="reader">The approval reader.</param>
public sealed class GetSupplierInvoiceApprovalQueryHandler(IRepository<PassiveInvoice> invoices, SupplierInvoiceApprovalReader reader)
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
        return await reader.ReadAsync(invoice, cancellationToken).ConfigureAwait(false);
    }
}
