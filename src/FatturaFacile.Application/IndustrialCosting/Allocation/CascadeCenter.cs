// <copyright file="CascadeCenter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.IndustrialCosting.Allocation;

/// <summary>A center taking part in the secondary allocation.</summary>
/// <param name="Id">The center.</param>
/// <param name="Category">The class.</param>
/// <param name="Order">The position in the waterfall.</param>
/// <param name="Primary">The primary costs.</param>
public sealed record CascadeCenter(Guid Id, string Category, int Order, decimal Primary);
