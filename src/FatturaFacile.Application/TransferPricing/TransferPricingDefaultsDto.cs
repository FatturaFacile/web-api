// <copyright file="TransferPricingDefaultsDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.TransferPricing;

/// <summary>The defaults proposed by the screens.</summary>
/// <param name="CorridorBufferPct">The warning zone inside the interquartile range.</param>
/// <param name="DefaultMarkupPct">The mark-up of a new agreement.</param>
public sealed record TransferPricingDefaultsDto(decimal CorridorBufferPct, decimal DefaultMarkupPct);
