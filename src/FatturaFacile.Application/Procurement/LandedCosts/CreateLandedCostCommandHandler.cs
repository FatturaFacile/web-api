// <copyright file="CreateLandedCostCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.Common;
using FatturaFacile.Application.Procurement.Fulfilment;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using MediatR;

namespace FatturaFacile.Application.Procurement.LandedCosts;

/// <summary>
/// Creates a draft landed cost and allocates it to the lines of the receipts (Laravel "LandedCostService::create").
/// </summary>
/// <param name="costs">The landed costs.</param>
/// <param name="allocations">The allocations.</param>
/// <param name="receipts">The goods receipts.</param>
/// <param name="receiptLines">The lines of the goods receipts.</param>
/// <param name="orderLines">The lines of the purchase orders.</param>
/// <param name="access">The landed cost access.</param>
/// <param name="context">The tenant, the clock and the document number series.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CreateLandedCostCommandHandler(
    IRepository<LandedCost> costs,
    IRepository<LandedCostAllocation> allocations,
    IRepository<PurchaseReceipt> receipts,
    IRepository<PurchaseReceiptLine> receiptLines,
    IRepository<PurchaseOrderLine> orderLines,
    LandedCostAccess access,
    FulfilmentContext context,
    IUnitOfWork unitOfWork)
    : IRequestHandler<CreateLandedCostCommand, LandedCostDto>
{
    /// <inheritdoc/>
    public Task<LandedCostDto> Handle(CreateLandedCostCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<LandedCostDto> HandleCoreAsync(CreateLandedCostCommand request, CancellationToken cancellationToken)
    {
        var input = request.Input;
        var receiptIds = input.PurchaseReceiptIds!.Select(id => Guid.Parse(id.Trim())).Distinct().ToList();
        var found = await receipts.ListAsync(r => receiptIds.Contains(r.Id), cancellationToken).ConfigureAwait(false);
        if (found.Count != receiptIds.Count)
        {
            throw ProcurementErrors.RuleViolation("purchase_receipt_ids", "A goods receipt does not exist in the active company.");
        }

        var costDate = input.CostDate!.Value;
        var number = await context.NextNumberAsync(DocumentTypes.LandedCost, costDate.Year, cancellationToken).ConfigureAwait(false);
        var amount = ProcurementDecimal.Round(input.Amount!.Value);
        var currency = string.IsNullOrWhiteSpace(input.Currency) ? "EUR" : input.Currency.Trim();
        var cost = new LandedCost(number, input.CostType!, input.AllocationMethod!, amount, currency, costDate);
        cost.AssignTenant(context.TenantId);
        cost.AssignCompany(found[0].CompanyId);
        cost.Describe(input.PassiveInvoiceId, input.SupplierId, ProcurementInputs.Text(input.Description));

        var bases = await BasesAsync(input.AllocationMethod!, receiptIds, cancellationToken).ConfigureAwait(false);
        var shares = LandedCostAllocationCalculator.Allocate(amount, bases);
        if (shares.Count == 0)
        {
            throw ProcurementErrors.RuleViolation("allocation_method", $"No receipt line has a {input.AllocationMethod} to allocate the cost on.");
        }

        await costs.AddAsync(cost, cancellationToken).ConfigureAwait(false);
        foreach (var share in shares)
        {
            var allocation = new LandedCostAllocation(cost.Id, share.PurchaseReceiptId, share.PurchaseReceiptLineId, share.Basis, share.Amount);
            allocation.AssignTenant(context.TenantId);
            await allocations.AddAsync(allocation, cancellationToken).ConfigureAwait(false);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await access.PresentAsync(cost, cancellationToken).ConfigureAwait(false);
    }

    private async Task<IReadOnlyList<LandedCostBasis>> BasesAsync(string method, List<Guid> receiptIds, CancellationToken cancellationToken)
    {
        var lines = await receiptLines.ListAsync(l => receiptIds.Contains(l.PurchaseReceiptId), cancellationToken).ConfigureAwait(false);
        var orderLineIds = lines.Select(l => l.PurchaseOrderLineId).Distinct().ToList();
        var orders = await orderLines.ListAsync(l => orderLineIds.Contains(l.Id), cancellationToken).ConfigureAwait(false);
        var byId = orders.ToDictionary(l => l.Id);
        return
        [
            .. lines
                .OrderBy(l => l.CreatedAt)
                .ThenBy(l => l.Id)
                .Select(l =>
                {
                    var order = byId[l.PurchaseOrderLineId];
                    return new LandedCostBasis(l.PurchaseReceiptId, l.Id, LandedCostAllocationCalculator.BasisOf(method, l.QuantityAccepted, l.UnitCost, order.UnitPrice, order.UnitWeight));
                }),
        ];
    }
}
