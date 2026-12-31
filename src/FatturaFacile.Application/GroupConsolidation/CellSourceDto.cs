// <copyright file="CellSourceDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.GroupConsolidation;

/// <summary>The lot a journal line comes from.</summary>
/// <param name="Kind">The kind.</param>
/// <param name="Source">Where the lot comes from.</param>
/// <param name="ItemReference">The item.</param>
/// <param name="LotReference">The lot reference.</param>
public sealed record CellSourceDto(string Kind, string Source, string ItemReference, string? LotReference);
