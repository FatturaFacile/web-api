// <copyright file="RmaStockOutcome.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.RmaEngine.Inspection;

/// <summary>
/// What the booking of the goods of an inspected line produced.
/// </summary>
/// <param name="MovementId">The stock movement, when the product moves stock.</param>
/// <param name="WarehouseId">The warehouse the goods were booked into.</param>
/// <param name="SupplierReturnId">The supplier return drafted for the goods.</param>
/// <param name="SupplierReturnNumber">The number of the supplier return.</param>
/// <param name="SupplierId">The supplier the goods go back to.</param>
public sealed record RmaStockOutcome(Guid? MovementId, Guid WarehouseId, Guid? SupplierReturnId, string? SupplierReturnNumber, Guid? SupplierId);
