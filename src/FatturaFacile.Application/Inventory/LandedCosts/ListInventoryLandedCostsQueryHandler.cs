// <copyright file="ListInventoryLandedCostsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Inventory.LandedCosts;

/// <summary>
/// Handles <see cref="ListInventoryLandedCostsQuery"/> (the legacy "LandedCostDocumentController::index").
/// </summary>
/// <param name="documents">The documents.</param>
/// <param name="links">The receipts of the documents.</param>
/// <param name="reader">The DTO builder.</param>
/// <param name="gridQuery">The grid engine.</param>
public sealed class ListInventoryLandedCostsQueryHandler(
    IRepository<InventoryLandedCostDocument> documents,
    IRepository<InventoryLandedCostReceipt> links,
    InventoryLandedCostReader reader,
    IGridQuery gridQuery)
    : IRequestHandler<ListInventoryLandedCostsQuery, GridResult<InventoryLandedCostDocumentDto>>
{
    /// <inheritdoc />
    public Task<GridResult<InventoryLandedCostDocumentDto>> Handle(ListInventoryLandedCostsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<InventoryLandedCostDocumentDto>> HandleCoreAsync(ListInventoryLandedCostsQuery request, CancellationToken cancellationToken)
    {
        var query = documents.Query();
        if (!string.IsNullOrEmpty(request.Status))
        {
            var status = request.Status;
            query = query.Where(d => d.Status == status);
        }

        if (Guid.TryParse(request.ReceiptId, out var receiptId))
        {
            var documentIds = (await links.ListAsync(l => l.PurchaseReceiptId == receiptId, cancellationToken).ConfigureAwait(false)).Select(l => l.DocumentId).ToArray();
            query = query.Where(d => documentIds.Contains(d.Id));
        }

        if (DateOnly.TryParseExact(request.From, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var from))
        {
            query = query.Where(d => d.DocumentDate >= from);
        }

        if (DateOnly.TryParseExact(request.To, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var to))
        {
            query = query.Where(d => d.DocumentDate <= to);
        }

        var ordered = query.OrderByDescending(d => d.DocumentDate).ThenByDescending(d => d.Number);
        var page = await gridQuery.ExecuteAsync(ordered, InventoryLandedCostListing.Columns, request.Grid, rows => rows, cancellationToken).ConfigureAwait(false);
        var rowsOfPage = page.Page is { } p ? p.Items : [];
        var presented = (await reader.PresentAsync([.. rowsOfPage], preview: null, cancellationToken).ConfigureAwait(false)).ToDictionary(d => d.Id);
        return page.Map(d => presented[d.Id]);
    }
}
