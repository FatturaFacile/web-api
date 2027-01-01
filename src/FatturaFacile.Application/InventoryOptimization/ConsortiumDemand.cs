// <copyright file="ConsortiumDemand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.InventoryOptimization;

/// <summary>The consortium demand.</summary>
/// <param name="MemberTenantId">The member tenant id.</param>
/// <param name="Sku">The sku.</param>
/// <param name="Name">The name.</param>
/// <param name="Quantity">The quantity.</param>
/// <param name="Value">The value.</param>
public sealed record ConsortiumDemand(Guid MemberTenantId, string Sku, string Name, decimal Quantity, decimal Value);
