// <copyright file="DssMovements.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AnalyticsDss;

/// <summary>Natural sign movements: revenue and payables are positive when they grow.</summary>
/// <param name="Revenue">The revenue.</param>
/// <param name="Cogs">The cost of goods sold.</param>
/// <param name="Opex">The operating expense.</param>
/// <param name="Depreciation">The depreciation.</param>
/// <param name="Cash">The cash movement.</param>
/// <param name="Receivable">The receivable movement.</param>
/// <param name="Payable">The payable movement.</param>
/// <param name="Inventory">The inventory movement.</param>
public sealed record DssMovements(
    decimal Revenue,
    decimal Cogs,
    decimal Opex,
    decimal Depreciation,
    decimal Cash,
    decimal Receivable,
    decimal Payable,
    decimal Inventory);
