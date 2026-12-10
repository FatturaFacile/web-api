// <copyright file="CpqLineDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using System.Text.Json;

namespace FatturaFacile.Application.Quoting.Quotes;

/// <summary>
/// A line of a quote revision; the amounts are strings with four decimals.
/// </summary>
/// <param name="Id">The line.</param>
/// <param name="SectionId">The section.</param>
/// <param name="LineType">The line type.</param>
/// <param name="SelectionMode">The selection mode.</param>
/// <param name="AlternativeGroup">The alternative group.</param>
/// <param name="IsDefaultSelected">Whether the line is selected by default.</param>
/// <param name="Sku">The SKU.</param>
/// <param name="Description">The description.</param>
/// <param name="Uom">The unit of measure.</param>
/// <param name="Quantity">The quantity.</param>
/// <param name="UnitPrice">The unit price.</param>
/// <param name="UnitCost">The unit cost.</param>
/// <param name="DiscountPercent">The discount in percent.</param>
/// <param name="DiscountFixed">The fixed discount.</param>
/// <param name="TierPrices">The volume prices.</param>
/// <param name="TaxRate">The VAT rate.</param>
/// <param name="SortOrder">The position.</param>
[SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The DTO mirrors the fields of a quote line.")]
public sealed record CpqLineDto(
    Guid Id,
    Guid? SectionId,
    string LineType,
    string SelectionMode,
    string? AlternativeGroup,
    bool IsDefaultSelected,
    string? Sku,
    string Description,
    string? Uom,
    string Quantity,
    string UnitPrice,
    string UnitCost,
    string DiscountPercent,
    string DiscountFixed,
    JsonElement? TierPrices,
    string TaxRate,
    int SortOrder);
