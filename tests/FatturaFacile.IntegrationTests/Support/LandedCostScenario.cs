// <copyright file="LandedCostScenario.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>
/// The goods the landed cost HTTP tests spread a cost over.
/// </summary>
/// <param name="World">The tenants and the users.</param>
/// <param name="Stock">The warehouse, its bins and its items.</param>
/// <param name="Order">The purchase order of both receipts.</param>
/// <param name="ReceiptA">The receipt of 10 of item A at 2.00 (4 of them sold; weighted average method).</param>
/// <param name="ReceiptB">The receipt of 30 of item B at 1.00 (nothing sold; standard cost method).</param>
public sealed record LandedCostScenario(InventoryWorld World, InventoryStockWorld Stock, Guid Order, Guid ReceiptA, Guid ReceiptB);
