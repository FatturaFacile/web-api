// <copyright file="GeoPriceOverrideInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.MultiBranch;

/// <summary>An item price as sent by a request.</summary>
/// <param name="ProductId">The product.</param>
/// <param name="OverrideUnitPrice">The unit price.</param>
/// <param name="MinQuantity">The quantity the price applies from; 1 when missing.</param>
public sealed record GeoPriceOverrideInput(Guid? ProductId, decimal? OverrideUnitPrice, decimal? MinQuantity);
