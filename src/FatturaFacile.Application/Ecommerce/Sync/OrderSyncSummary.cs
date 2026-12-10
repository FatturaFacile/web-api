// <copyright file="OrderSyncSummary.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Ecommerce.Sync;

/// <summary>
/// The outcome of an order pull.
/// </summary>
/// <param name="Imported">The orders that became sales orders.</param>
/// <param name="Updated">The orders whose status changed.</param>
/// <param name="Duplicates">The orders that were imported before and did not change.</param>
/// <param name="Failed">The orders that could not be imported.</param>
public sealed record OrderSyncSummary(int Imported, int Updated, int Duplicates, int Failed);
