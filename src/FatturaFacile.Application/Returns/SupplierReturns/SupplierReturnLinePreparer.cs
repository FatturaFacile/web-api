// <copyright file="SupplierReturnLinePreparer.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Returns.Common;
using FatturaFacile.Application.Returns.CustomerReturns;
using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Returns;

namespace FatturaFacile.Application.Returns.SupplierReturns;

/// <summary>
/// Checks and prices the lines of a return to the supplier (Laravel "SupplierReturnService::resolveLines"): the products must exist,
/// and a line tied to a goods receipt line cannot exceed what that receipt brought in less what other returns took back.
/// </summary>
/// <param name="products">The products.</param>
/// <param name="receiptItems">The goods receipt lines.</param>
/// <param name="returns">The supplier returns.</param>
/// <param name="returnLines">The lines of the supplier returns.</param>
/// <param name="suppliers">The suppliers.</param>
public sealed class SupplierReturnLinePreparer(
    IRepository<CatalogProduct> products,
    IRepository<GoodsReceiptItem> receiptItems,
    IRepository<SupplierReturn> returns,
    IRepository<SupplierReturnLine> returnLines,
    IRepository<Supplier> suppliers)
{
    /// <summary>
    /// Gets the value of the lines, the credit a return expects by default.
    /// </summary>
    /// <param name="lines">The lines.</param>
    /// <returns>The sum of quantity times cost, to cents.</returns>
    public static decimal Total(IEnumerable<PreparedSupplierReturnLine> lines)
    {
        ArgumentNullException.ThrowIfNull(lines);
        return ReturnEligibilityCalculator.Cents(lines.Sum(l => l.Quantity * l.UnitCost));
    }

    /// <summary>
    /// Requires that a supplier exists in the company.
    /// </summary>
    /// <param name="supplierId">The supplier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the supplier is checked.</returns>
    /// <exception cref="FatturaFacile.Domain.Exceptions.FieldRuleViolationException">The supplier does not exist.</exception>
    public async Task EnsureSupplierAsync(Guid supplierId, CancellationToken cancellationToken)
    {
        if (!await suppliers.AnyAsync(s => s.Id == supplierId, cancellationToken).ConfigureAwait(false))
        {
            throw ReturnsErrors.UnknownSupplier();
        }
    }

    /// <summary>
    /// Checks and prices the lines of a return.
    /// </summary>
    /// <param name="lines">The lines sent.</param>
    /// <param name="exceptReturnId">The return that is being changed, whose own lines do not count against the receipt.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The lines, priced.</returns>
    public Task<IReadOnlyList<PreparedSupplierReturnLine>> PrepareAsync(IReadOnlyList<SupplierReturnDraftLine> lines, Guid? exceptReturnId, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(lines);
        return PrepareCoreAsync(lines, exceptReturnId, cancellationToken);
    }

    private async Task<IReadOnlyList<PreparedSupplierReturnLine>> PrepareCoreAsync(IReadOnlyList<SupplierReturnDraftLine> lines, Guid? exceptReturnId, CancellationToken cancellationToken)
    {
        var prepared = new List<PreparedSupplierReturnLine>();
        var requested = new Dictionary<Guid, decimal>();
        for (var index = 0; index < lines.Count; index++)
        {
            var line = lines[index];
            var product = await products.GetByIdAsync(line.ProductId, cancellationToken).ConfigureAwait(false) ?? throw ReturnsErrors.SupplierLineProduct(index);
            var quantity = ReturnEligibilityCalculator.Fourth(line.Quantity);
            var named = line.Description ?? product.Name;
            var description = named.Length > SupplierReturnLine.DescriptionMaxLength ? named[..SupplierReturnLine.DescriptionMaxLength] : named;
            if (line.GoodsReceiptItemId is { } receiptItemId)
            {
                var item = await receiptItems.GetByIdAsync(receiptItemId, cancellationToken).ConfigureAwait(false);
                if (item is null || item.ProductId != product.Id)
                {
                    throw ReturnsErrors.ReceiptLineOther(index);
                }

                requested[receiptItemId] = requested.GetValueOrDefault(receiptItemId) + quantity;
                var available = item.Quantity - await SentBackAsync(receiptItemId, exceptReturnId, cancellationToken).ConfigureAwait(false);
                if (requested[receiptItemId] > available)
                {
                    throw ReturnsErrors.SupplierTooMuch(index, ReturnEligibilityCalculator.Fourth(available), description);
                }
            }

            prepared.Add(new PreparedSupplierReturnLine(
                product.Id,
                description,
                quantity,
                ReturnEligibilityCalculator.Fourth(line.UnitCost ?? product.CostPrice),
                line.GoodsReceiptItemId,
                line.RmaLineId,
                line.SerialNumber,
                line.LotNumber));
        }

        return prepared;
    }

    private async Task<decimal> SentBackAsync(Guid receiptItemId, Guid? exceptReturnId, CancellationToken cancellationToken)
    {
        var taken = await returnLines.ListAsync(l => l.GoodsReceiptItemId == receiptItemId, cancellationToken).ConfigureAwait(false);
        var returnIds = taken.Select(l => l.SupplierReturnId).Distinct().ToList();
        var counted = (await returns.ListAsync(r => returnIds.Contains(r.Id) && r.Status != SupplierReturnStatuses.Cancelled, cancellationToken).ConfigureAwait(false))
            .Where(r => r.Id != exceptReturnId)
            .Select(r => r.Id)
            .ToHashSet();
        return taken.Where(l => counted.Contains(l.SupplierReturnId)).Sum(l => l.Quantity);
    }
}
