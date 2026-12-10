// <copyright file="PublicQuoteItemDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Responses;
using FatturaFacile.Application.Sales.Quotes;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.Sales.Cpq;

/// <summary>
/// A quote line as the customer sees it: no cost, no margin.
/// </summary>
/// <param name="Id">The identifier.</param>
/// <param name="Description">The description.</param>
/// <param name="Quantity">The quantity.</param>
/// <param name="UnitPrice">The unit price.</param>
/// <param name="TaxRate">The tax rate.</param>
/// <param name="DiscountPercentage">The discount percentage.</param>
/// <param name="LineTotal">The line total.</param>
/// <param name="IsOptional">Whether the line is optional.</param>
/// <param name="IsSelected">Whether the optional line is taken.</param>
/// <param name="Specs">The labels of the configuration of the line.</param>
public sealed record PublicQuoteItemDto(
    Guid Id,
    string Description,
    [property: FixedScaleDecimal(4)] decimal Quantity,
    [property: FixedScaleDecimal(4)] decimal UnitPrice,
    [property: FixedScaleDecimal(2)] decimal TaxRate,
    [property: FixedScaleDecimal(2)] decimal DiscountPercentage,
    [property: FixedScaleDecimal(2)] decimal LineTotal,
    bool IsOptional,
    bool IsSelected,
    JsonElement Specs)
{
    /// <summary>
    /// Builds the customer view of a line.
    /// </summary>
    /// <param name="item">The line.</param>
    /// <returns>The DTO.</returns>
    public static PublicQuoteItemDto From(QuoteItem item)
    {
        ArgumentNullException.ThrowIfNull(item);
        return new PublicQuoteItemDto(
            item.Id,
            item.Description,
            item.Quantity,
            item.UnitPrice,
            item.TaxRate,
            item.DiscountPercentage,
            item.LineTotal,
            item.IsOptional,
            item.IsSelected,
            LabelsOf(item));
    }

    private static JsonElement LabelsOf(QuoteItem item) =>
        ConfigurationSnapshots.Parse(item.ConfigurationSnapshot) is { ValueKind: JsonValueKind.Object } snapshot
        && snapshot.TryGetProperty("labels", out var labels)
        && labels.ValueKind is not (JsonValueKind.Null or JsonValueKind.Undefined)
            ? labels.Clone()
            : JsonSerializer.SerializeToElement(Array.Empty<string>());
}
