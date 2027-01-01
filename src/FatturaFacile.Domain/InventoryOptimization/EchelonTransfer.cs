// <copyright file="EchelonTransfer.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.InventoryOptimization;

/// <summary>The echelon transfer.</summary>
/// <param name="SourceWarehouseId">The source warehouse id.</param>
/// <param name="Quantity">The quantity.</param>
/// <param name="SourceAvailable">The source available.</param>
/// <param name="SourceExcess">The source excess.</param>
/// <param name="Cost">The cost.</param>
/// <param name="Savings">The savings.</param>
public sealed record EchelonTransfer(Guid SourceWarehouseId, double Quantity, double SourceAvailable, double SourceExcess, double Cost, double Savings);
