// <copyright file="GeneratedVariantsDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Inventory.Variants;

/// <summary>
/// The outcome of generating the variants of an attribute matrix.
/// </summary>
/// <param name="Created">The variants that were created.</param>
/// <param name="CreatedCount">The number of created variants.</param>
/// <param name="SkippedCount">The number of combinations that already had a variant.</param>
public sealed record GeneratedVariantsDto(IReadOnlyList<ProductVariantDto> Created, int CreatedCount, int SkippedCount);
