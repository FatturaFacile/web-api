// <copyright file="ListInventoryLandedCostsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Inventory.LandedCosts;

/// <summary>
/// Lists the landed cost documents, newest first.
/// </summary>
/// <param name="Grid">The grid request.</param>
/// <param name="Status">The status to keep.</param>
/// <param name="ReceiptId">The receipt the documents are spread over.</param>
/// <param name="From">The first document date to keep (yyyy-MM-dd).</param>
/// <param name="To">The last document date to keep (yyyy-MM-dd).</param>
public sealed record ListInventoryLandedCostsQuery(GridRequest Grid, string? Status, string? ReceiptId, string? From, string? To) : IQuery<GridResult<InventoryLandedCostDocumentDto>>;
