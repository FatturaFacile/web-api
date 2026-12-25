// <copyright file="GeoSurchargeTerms.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.MultiBranch;

namespace FatturaFacile.Application.MultiBranch;

/// <summary>The transport surcharge of a price list, with the amounts in the output currency.</summary>
/// <param name="Type">The surcharge type.</param>
/// <param name="Value">The fixed amount or percentage.</param>
/// <param name="Tiers">The weight tiers, in any order.</param>
public sealed record GeoSurchargeTerms(string Type, decimal Value, IReadOnlyList<GeoWeightTier> Tiers);
