// <copyright file="PostLandedCostCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.Common;
using FatturaFacile.Application.Procurement.Fulfilment;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Procurement.LandedCosts;

/// <summary>
/// Posts a draft landed cost (Laravel "LandedCostService::post"): each share is added to its receipt line and receipt. The
/// cost is capitalised in the general ledger by <see cref="LandedCostJournalPoster"/>; the stock valuation is not ported (see the README).
/// </summary>
/// <param name="access">The landed cost access.</param>
/// <param name="receipts">The goods receipts.</param>
/// <param name="receiptLines">The lines of the goods receipts.</param>
/// <param name="costs">The landed costs.</param>
/// <param name="journal">The ledger entry of the cost.</param>
/// <param name="context">The tenant and the clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class PostLandedCostCommandHandler(
    LandedCostAccess access,
    IRepository<PurchaseReceipt> receipts,
    IRepository<PurchaseReceiptLine> receiptLines,
    IRepository<LandedCost> costs,
    ILandedCostJournalPoster journal,
    FulfilmentContext context,
    IUnitOfWork unitOfWork)
    : IRequestHandler<PostLandedCostCommand, LandedCostDto>
{
    /// <inheritdoc/>
    public Task<LandedCostDto> Handle(PostLandedCostCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<LandedCostDto> HandleCoreAsync(PostLandedCostCommand request, CancellationToken cancellationToken)
    {
        var cost = await access.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        if (!string.Equals(cost.Status, LandedCostStatuses.Draft, StringComparison.Ordinal))
        {
            throw ProcurementErrors.RuleViolation("status", $"A landed cost in status {cost.Status} cannot be posted.");
        }

        foreach (var allocation in await access.AllocationsOfAsync(cost.Id, cancellationToken).ConfigureAwait(false))
        {
            var line = await receiptLines.GetByIdAsync(allocation.PurchaseReceiptLineId, cancellationToken).ConfigureAwait(false)
                ?? throw LandedCostErrors.ReceiptMissing();
            var receipt = await receipts.GetByIdAsync(allocation.PurchaseReceiptId, cancellationToken).ConfigureAwait(false)
                ?? throw LandedCostErrors.ReceiptMissing();
            line.AddLandedCost(allocation.AllocatedAmount);
            receipt.AddLandedCost(allocation.AllocatedAmount);
            receiptLines.Update(line);
            receipts.Update(receipt);
        }

        cost.Post(context.UtcNow);
        cost.LinkJournalEntry(await journal.PostAsync(cost, cancellationToken).ConfigureAwait(false));
        costs.Update(cost);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await access.PresentAsync(cost, cancellationToken).ConfigureAwait(false);
    }
}
