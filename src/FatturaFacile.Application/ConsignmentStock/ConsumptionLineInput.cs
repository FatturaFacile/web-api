// <copyright file="ConsumptionLineInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ConsignmentStock;

/// <summary>
/// A line of a consumption declaration.
/// </summary>
/// <param name="ProductId">The product.</param>
/// <param name="ConsumedQty">The consumed quantity (direct mode).</param>
/// <param name="CountedRemainingQty">The shelf count (shelf difference mode).</param>
public sealed record ConsumptionLineInput(Guid? ProductId, decimal? ConsumedQty, decimal? CountedRemainingQty);
