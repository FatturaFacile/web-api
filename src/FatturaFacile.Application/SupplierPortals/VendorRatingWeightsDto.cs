// <copyright file="VendorRatingWeightsDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>The weights of the four KPIs; they add up to 100.</summary>
/// <param name="Delivery">Delivery punctuality.</param>
/// <param name="Quality">Incoming goods quality.</param>
/// <param name="Price">Price competitiveness.</param>
/// <param name="Compliance">Document compliance.</param>
public sealed record VendorRatingWeightsDto(string Delivery, string Quality, string Price, string Compliance);
