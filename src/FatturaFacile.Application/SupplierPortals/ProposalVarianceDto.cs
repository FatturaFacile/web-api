// <copyright file="ProposalVarianceDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>The differences of a proposal line.</summary>
/// <param name="QuantityPercent">The quantity change in percent.</param>
/// <param name="PricePercent">The price change in percent.</param>
/// <param name="DeliveryDays">The date change in days.</param>
public sealed record ProposalVarianceDto(string? QuantityPercent, string? PricePercent, int? DeliveryDays);
