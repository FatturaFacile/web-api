// <copyright file="CostElementsDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ProductionOrders;

/// <summary>The cost elements of an order.</summary>
/// <param name="Material">Material.</param>
/// <param name="Labor">Labour.</param>
/// <param name="Overhead">Overhead.</param>
/// <param name="Subcontract">Subcontracting.</param>
public sealed record CostElementsDto(CostElementDto Material, CostElementDto Labor, CostElementDto Overhead, CostElementDto Subcontract);
