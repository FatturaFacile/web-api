// <copyright file="PurchaseDraftResultDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.InventoryOptimization;

/// <summary>The purchase draft result dto.</summary>
/// <param name="RequisitionId">The requisition id.</param>
/// <param name="RequisitionNumber">The requisition number.</param>
/// <param name="Lines">The lines.</param>
/// <param name="Quantity">The quantity.</param>
/// <param name="EstimatedAmount">The estimated amount.</param>
public sealed record PurchaseDraftResultDto(Guid RequisitionId, string RequisitionNumber, int Lines, decimal Quantity, decimal EstimatedAmount);
