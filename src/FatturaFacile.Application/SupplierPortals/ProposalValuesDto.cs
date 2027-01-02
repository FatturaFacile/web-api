// <copyright file="ProposalValuesDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>Quantity, price and date of a proposal line.</summary>
/// <param name="Quantity">The quantity.</param>
/// <param name="UnitPrice">The net unit price.</param>
/// <param name="DeliveryDate">The delivery date.</param>
public sealed record ProposalValuesDto(string? Quantity, string? UnitPrice, DateOnly? DeliveryDate);
