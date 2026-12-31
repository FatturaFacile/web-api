// <copyright file="BundleDeltaDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.LocalizationAdmin;

/// <summary>What changed since a version.</summary>
/// <param name="Added">The new customised texts.</param>
/// <param name="Updated">The changed texts.</param>
/// <param name="Deleted">The keys no longer customised.</param>
public sealed record BundleDeltaDto(IReadOnlyDictionary<string, string> Added, IReadOnlyDictionary<string, string> Updated, IReadOnlyList<string> Deleted);
