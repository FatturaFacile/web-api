// <copyright file="SupplierInvoiceApprovalFlagger.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Procurement.Approvals;

/// <summary>
/// Sets the starting approval state of a new supplier invoice (Laravel "PassiveInvoiceApprovalService::flagNewInvoice"):
/// with an approval matrix of the invoices it waits for a submission. Credit notes are never paid, so they stay out.
/// </summary>
/// <param name="matrices">The approval matrices of the tenant.</param>
public sealed class SupplierInvoiceApprovalFlagger(IRepository<ApprovalMatrix> matrices)
{
    /// <summary>Flags a new invoice before it is saved.</summary>
    /// <param name="invoice">The invoice.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The task.</returns>
    public Task FlagAsync(PassiveInvoice invoice, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(invoice);
        return invoice.IsCreditNote ? Task.CompletedTask : FlagCoreAsync(invoice, cancellationToken);
    }

    private async Task FlagCoreAsync(PassiveInvoice invoice, CancellationToken cancellationToken)
    {
        var target = ApprovalMatrixTargets.StoredType(ApprovalMatrixTargets.PassiveInvoice);
        if (await matrices.AnyAsync(m => m.IsActive && m.TargetEntityType == target, cancellationToken).ConfigureAwait(false))
        {
            invoice.AwaitSubmission();
        }
    }
}
