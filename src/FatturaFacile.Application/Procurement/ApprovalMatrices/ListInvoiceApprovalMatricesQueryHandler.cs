// <copyright file="ListInvoiceApprovalMatricesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Procurement;
using MediatR;

namespace FatturaFacile.Application.Procurement.ApprovalMatrices;

/// <summary>
/// Lists the active approval matrices of supplier invoices (Laravel "InvoiceApprovalController::matrices").
/// </summary>
/// <param name="reader">The matrix reader.</param>
public sealed class ListInvoiceApprovalMatricesQueryHandler(ApprovalMatrixReader reader)
    : IRequestHandler<ListInvoiceApprovalMatricesQuery, IReadOnlyList<InvoiceApprovalMatrixDto>>
{
    /// <inheritdoc />
    public Task<IReadOnlyList<InvoiceApprovalMatrixDto>> Handle(ListInvoiceApprovalMatricesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(cancellationToken);
    }

    private async Task<IReadOnlyList<InvoiceApprovalMatrixDto>> HandleCoreAsync(CancellationToken cancellationToken)
    {
        var views = await reader.ActiveAsync([ApprovalMatrixTargets.StoredType(ApprovalMatrixTargets.PassiveInvoice)], cancellationToken).ConfigureAwait(false);
        return [.. views.Select(ApprovalMatrixPresenter.Invoice)];
    }
}
