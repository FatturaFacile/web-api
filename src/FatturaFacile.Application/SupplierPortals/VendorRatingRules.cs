// <copyright file="VendorRatingRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>The weights, thresholds and window in force.</summary>
/// <param name="Delivery">Delivery weight.</param>
/// <param name="Quality">Quality weight.</param>
/// <param name="Price">Price weight.</param>
/// <param name="Compliance">Compliance weight.</param>
/// <param name="ThresholdA">Tier A.</param>
/// <param name="ThresholdB">Tier B.</param>
/// <param name="ThresholdC">Tier C.</param>
/// <param name="WindowMonths">Rolling window.</param>
public sealed record VendorRatingRules(decimal Delivery, decimal Quality, decimal Price, decimal Compliance, decimal ThresholdA, decimal ThresholdB, decimal ThresholdC, int WindowMonths);
