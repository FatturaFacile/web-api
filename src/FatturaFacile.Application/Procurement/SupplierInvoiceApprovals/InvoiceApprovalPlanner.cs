// <copyright file="InvoiceApprovalPlanner.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.ApprovalMatrices;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Purchases;

namespace FatturaFacile.Application.Procurement.SupplierInvoiceApprovals;

/// <summary>
/// Plans the approval of a supplier invoice from the approval matrices of the invoices (see <see cref="ApprovalMatrixPlan"/>).
/// </summary>
/// <param name="reader">The approval matrix reader.</param>
public sealed class InvoiceApprovalPlanner(ApprovalMatrixReader reader)
{
    /// <summary>
    /// Plans the approval of an invoice.
    /// </summary>
    /// <param name="invoice">The invoice.</param>
    /// <param name="costCenterId">The cost center of the submission.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The levels to go through; empty when nothing has to be approved.</returns>
    public Task<IReadOnlyList<ApprovalLevel>> PlanAsync(PassiveInvoice invoice, Guid? costCenterId, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(invoice);
        return PlanCoreAsync(invoice.TotalAmount, costCenterId, cancellationToken);
    }

    private async Task<IReadOnlyList<ApprovalLevel>> PlanCoreAsync(decimal amount, Guid? costCenterId, CancellationToken cancellationToken)
    {
        var matrices = await reader.ActiveAsync([ApprovalMatrixTargets.StoredType(ApprovalMatrixTargets.PassiveInvoice)], cancellationToken).ConfigureAwait(false);
        return ApprovalMatrixPlan.Levels(matrices, amount, costCenterId);
    }
}
