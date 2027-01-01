// <copyright file="ChangeProposalLineInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>The proposed values of one order line; an empty value means unchanged.</summary>
/// <param name="PurchaseOrderLineId">The order line.</param>
/// <param name="Quantity">The proposed quantity.</param>
/// <param name="UnitPrice">The proposed net unit price.</param>
/// <param name="DeliveryDate">The proposed delivery date.</param>
/// <param name="Note">The note.</param>
public sealed record ChangeProposalLineInput(Guid PurchaseOrderLineId, decimal? Quantity, decimal? UnitPrice, DateOnly? DeliveryDate, string? Note);
