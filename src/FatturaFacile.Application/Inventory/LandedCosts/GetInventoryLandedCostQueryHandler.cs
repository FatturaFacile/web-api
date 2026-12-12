// <copyright file="GetInventoryLandedCostQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Inventory.Shared;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Inventory.LandedCosts;

/// <summary>
/// Handles <see cref="GetInventoryLandedCostQuery"/> (the legacy "LandedCostDocumentController::show"): a draft that cannot be allocated
/// any more (its receipts changed) shows no shares; applying it reports the error.
/// </summary>
/// <param name="documents">The documents.</param>
/// <param name="links">The receipts of the documents.</param>
/// <param name="allocator">The allocation engine.</param>
/// <param name="reader">The DTO builder.</param>
public sealed class GetInventoryLandedCostQueryHandler(
    IRepository<InventoryLandedCostDocument> documents,
    IRepository<InventoryLandedCostReceipt> links,
    InventoryLandedCostAllocator allocator,
    InventoryLandedCostReader reader)
    : IRequestHandler<GetInventoryLandedCostQuery, InventoryLandedCostDocumentDto>
{
    /// <inheritdoc />
    public Task<InventoryLandedCostDocumentDto> Handle(GetInventoryLandedCostQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<InventoryLandedCostDocumentDto> HandleCoreAsync(GetInventoryLandedCostQuery query, CancellationToken cancellationToken)
    {
        var document = await documents.GetByIdAsync(query.Id, cancellationToken).ConfigureAwait(false) ?? throw EntityNotFoundException.For(nameof(InventoryLandedCostDocument), query.Id);
        IReadOnlyList<LandedCostLine>? preview = null;
        if (string.Equals(document.Status, InventoryLandedCostStatuses.Draft, StringComparison.Ordinal))
        {
            var receiptIds = (await links.ListAsync(l => l.DocumentId == document.Id, cancellationToken).ConfigureAwait(false)).Select(l => l.PurchaseReceiptId).ToList();
            try
            {
                preview = await allocator.AllocateAsync(document.AllocationKey, InventoryMath.Amount(document.TotalAmount * document.ExchangeRate), receiptIds, cancellationToken).ConfigureAwait(false);
            }
            catch (FieldRuleViolationException)
            {
                preview = [];
            }
        }

        return (await reader.PresentAsync([document], preview, cancellationToken).ConfigureAwait(false))[0];
    }
}
