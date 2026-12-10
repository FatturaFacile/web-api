// <copyright file="QuoteSnapshotLine.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;

namespace FatturaFacile.Application.Quoting.Snapshots;

/// <summary>
/// A line of a quote as frozen in a snapshot; it is also the input of the pricing calculator.
/// </summary>
/// <param name="Id">The line.</param>
/// <param name="OriginId">The line of the first revision it descends from.</param>
/// <param name="SectionId">The section.</param>
/// <param name="SectionOriginId">The origin of the section.</param>
/// <param name="LineType">The line type.</param>
/// <param name="SelectionMode">The selection mode.</param>
/// <param name="AlternativeGroup">The alternative group.</param>
/// <param name="IsDefaultSelected">Whether the line is selected by default.</param>
/// <param name="Sku">The SKU.</param>
/// <param name="Description">The description.</param>
/// <param name="LongDescription">The long description.</param>
/// <param name="Uom">The unit of measure.</param>
/// <param name="ResourceRole">The resource role.</param>
/// <param name="Quantity">The quantity.</param>
/// <param name="UnitPrice">The unit price.</param>
/// <param name="UnitCost">The unit cost.</param>
/// <param name="DiscountPercent">The discount in percent.</param>
/// <param name="DiscountFixed">The fixed discount.</param>
/// <param name="TierPrices">The volume prices.</param>
/// <param name="TaxRate">The VAT rate in percent.</param>
/// <param name="ProductId">The product.</param>
[SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "A snapshot line mirrors the columns of a quote line.")]
public sealed record QuoteSnapshotLine(
    Guid Id,
    Guid OriginId,
    Guid? SectionId,
    Guid? SectionOriginId,
    string LineType,
    string SelectionMode,
    string? AlternativeGroup,
    bool IsDefaultSelected,
    string? Sku,
    string Description,
    string? LongDescription,
    string? Uom,
    string? ResourceRole,
    decimal Quantity,
    decimal UnitPrice,
    decimal UnitCost,
    decimal DiscountPercent,
    decimal DiscountFixed,
    IReadOnlyList<QuoteTierPrice>? TierPrices,
    decimal TaxRate,
    Guid? ProductId);
