// <copyright file="RunOverride.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.TransferPricing;

/// <summary>A manual reclassification of a cost.</summary>
/// <param name="Classification">The new treatment.</param>
/// <param name="Note">The audit note.</param>
public sealed record RunOverride(string Classification, string Note);
