// <copyright file="BarcodeLookupResult.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Inventory.Scanning;

/// <summary>
/// The things a scanned code stands for.
/// </summary>
/// <param name="Code">The code that was looked up, trimmed.</param>
/// <param name="Gs1">The decoded GS1 elements: an object, or an empty list when the code is not GS1 (as the legacy API answers).</param>
/// <param name="Matches">The matches: items, bins, lots and serial numbers, each with its "type" and its stock.</param>
public sealed record BarcodeLookupResult(string Code, object Gs1, IReadOnlyList<IReadOnlyDictionary<string, object?>> Matches);
