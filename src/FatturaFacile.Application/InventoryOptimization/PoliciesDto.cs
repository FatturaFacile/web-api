// <copyright file="PoliciesDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.InventoryOptimization;

/// <summary>The policies dto.</summary>
/// <param name="Default">The default.</param>
/// <param name="Warehouses">The warehouses.</param>
public sealed record PoliciesDto(PolicyDto Default, IReadOnlyList<PolicyDto> Warehouses);
