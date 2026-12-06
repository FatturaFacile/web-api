// <copyright file="RfqCreator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Buying.Requisitions;
using FatturaFacile.Application.Procurement.Common;
using FatturaFacile.Domain.Buying.Requisitions;
using FatturaFacile.Domain.Buying.Rfqs;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Procurement.Rfqs;

/// <summary>
/// Creates a draft RFQ (Laravel "CreateRfqHandler"): the header, the lines (which book the quoted quantity of their source
/// requisition lines) and one pending invitation per supplier.
/// </summary>
/// <param name="rfqs">The RFQ repository.</param>
/// <param name="requisitions">The requisition repository.</param>
/// <param name="lineWriter">The RFQ line writer.</param>
/// <param name="sourcing">The requisition sourcing.</param>
/// <param name="inviter">The supplier inviter.</param>
/// <param name="workspace">The RFQ workspace.</param>
/// <param name="tenants">The tenant provider.</param>
public sealed class RfqCreator(
    IRepository<Rfq> rfqs,
    IRepository<PurchaseRequisition> requisitions,
    RfqLineWriter lineWriter,
    RfqRequisitionSourcing sourcing,
    RfqSupplierInviter inviter,
    RfqWorkspace workspace,
    ITenantProvider tenants)
{
    private const string DefaultCurrency = "EUR";

    /// <summary>
    /// Creates and stores the RFQ.
    /// </summary>
    /// <param name="draft">The draft.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The stored RFQ.</returns>
    /// <exception cref="Exceptions.RequestValidationException">The requisition, a supplier or a line is invalid, or no line is left.</exception>
    public Task<Rfq> CreateAsync(RfqDraft draft, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(draft);
        return CreateCoreAsync(draft, cancellationToken);
    }

    private static RfqLineInput LineOf(QuotableLine line) => new()
    {
        SourceRequisitionLineId = line.Id,
        InternalSku = line.InternalSku,
        Description = line.Description,
        Quantity = line.RemainingQuantity,
        Uom = line.Uom,
        TargetUnitPrice = line.EstimatedUnitPrice > 0m ? line.EstimatedUnitPrice : null,
        RequestedDeliveryDate = line.RequiredByDate,
    };

    private async Task<Rfq> CreateCoreAsync(RfqDraft draft, CancellationToken cancellationToken)
    {
        var lines = draft.Lines;
        var currency = draft.Currency.Trim().ToUpperInvariant();
        var costCenterId = draft.CostCenterId;
        if (draft.PurchaseRequisitionId is { } requisitionId)
        {
            await EnsureRequisitionExistsAsync(requisitionId, cancellationToken).ConfigureAwait(false);
            if (lines.Count == 0)
            {
                var quotable = await sourcing.QuotableLinesAsync([requisitionId], lineIds: null, cancellationToken).ConfigureAwait(false);
                lines = [.. quotable.Select(LineOf)];
                currency = currency.Length == 0 && quotable.Count > 0 ? quotable[0].Currency : currency;
                costCenterId ??= quotable.Count > 0 ? quotable[0].CostCenterId : null;
            }
        }

        if (lines.Count == 0)
        {
            throw ProcurementErrors.RuleViolation("lines", "A request for quotation needs at least one line.");
        }

        var invited = await inviter.ResolveAsync(draft.SupplierIds, cancellationToken).ConfigureAwait(false);
        var number = await workspace.NextNumberAsync(cancellationToken).ConfigureAwait(false);
        var rfq = new Rfq(number, draft.Title.Trim());
        rfq.AssignTenant(tenants.TenantId);
        rfq.Revise(new RfqHeader(
            draft.Title.Trim(),
            ProcurementInputs.Text(draft.Description),
            currency.Length == 0 ? DefaultCurrency : currency,
            ProcurementInputs.Text(draft.Incoterms),
            draft.Deadline,
            draft.ExpectedDeliveryDate,
            draft.Weights,
            draft.SealedBidding,
            costCenterId,
            ProcurementInputs.Text(draft.Notes)));
        rfq.SetOrigin(draft.PurchaseRequisitionId, workspace.UserId);
        await rfqs.AddAsync(rfq, cancellationToken).ConfigureAwait(false);
        await lineWriter.WriteAsync(rfq, lines, cancellationToken).ConfigureAwait(false);
        await inviter.InviteAsync(rfq, invited, cancellationToken).ConfigureAwait(false);
        await workspace.RecordCreatedAsync(rfq, invited.Count, lines.Count, cancellationToken).ConfigureAwait(false);
        await workspace.SaveAsync(cancellationToken).ConfigureAwait(false);
        return rfq;
    }

    private async Task EnsureRequisitionExistsAsync(Guid id, CancellationToken cancellationToken)
    {
        if (!await requisitions.AnyAsync(r => r.Id == id, cancellationToken).ConfigureAwait(false))
        {
            throw ProcurementErrors.RuleViolation("purchase_requisition_id", "The selected purchase requisition id is invalid.");
        }
    }
}
