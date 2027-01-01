// <copyright file="VendorRatingWeightsInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>The weights sent by the caller.</summary>
/// <param name="Delivery">Delivery punctuality.</param>
/// <param name="Quality">Incoming goods quality.</param>
/// <param name="Price">Price competitiveness.</param>
/// <param name="Compliance">Document compliance.</param>
public sealed record VendorRatingWeightsInput(decimal? Delivery, decimal? Quality, decimal? Price, decimal? Compliance);
