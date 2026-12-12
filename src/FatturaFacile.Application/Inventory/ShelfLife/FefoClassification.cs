// <copyright file="FefoClassification.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Inventory.ShelfLife;

/// <summary>
/// The stock of an item in a warehouse sorted into what can be shipped, in picking order, and what cannot, counted by reason.
/// </summary>
/// <param name="Eligible">The stock records that can be shipped, in picking order.</param>
/// <param name="Excluded">The quantity that cannot be shipped, by reason ("bin_locked", "restricted_zone", "lot_blocked", "expired", "below_min_shelf_life").</param>
/// <param name="Physical">The quantity on the shelves that is not held.</param>
/// <param name="Compliant">The part of it that can be shipped.</param>
public sealed record FefoClassification(IReadOnlyList<FefoCandidate> Eligible, IReadOnlyDictionary<string, decimal> Excluded, decimal Physical, decimal Compliant);
