// <copyright file="DockAdrItem.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.DockScheduling;

/// <summary>A product quantity of a load.</summary>
/// <param name="ProductId">The product id.</param>
/// <param name="Quantity">The quantity.</param>
public sealed record DockAdrItem(
    Guid ProductId, decimal Quantity);
