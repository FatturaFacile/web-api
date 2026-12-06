// <copyright file="QuoteItemDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using System.Text.Json.Serialization;
using FatturaFacile.Application.Responses;

namespace FatturaFacile.Application.Sales.Quotes;

/// <summary>
/// A quote line as exposed by the API: the stored attributes with decimals as fixed-scale strings. The industrial cost,
/// the labor cost, the margin and the cost inside the configuration snapshot are omitted for the roles that may not see
/// them.
/// </summary>
/// <param name="Id">The line identifier.</param>
/// <param name="QuoteId">The owning quote.</param>
/// <param name="ProductId">The linked product.</param>
/// <param name="Description">The description.</param>
/// <param name="Quantity">The quantity, serialized with four decimals.</param>
/// <param name="UnitPrice">The unit price, serialized with four decimals.</param>
/// <param name="TaxRate">The VAT rate percentage, serialized with two decimals.</param>
/// <param name="DiscountPercentage">The discount percentage, serialized with two decimals.</param>
/// <param name="LineTotal">The taxable total of the line, serialized with two decimals.</param>
/// <param name="CreatedAt">The creation time.</param>
/// <param name="UpdatedAt">The last update time.</param>
/// <param name="TenantId">The owning tenant.</param>
/// <param name="TaxCodeId">The tax code.</param>
/// <param name="CostPrice">The industrial cost price (four decimals), omitted when the caller may not see costs.</param>
/// <param name="MarginPercentage">The margin percentage (two decimals), omitted when the caller may not see costs.</param>
/// <param name="Uom">The unit of measure.</param>
/// <param name="Notes">The notes.</param>
/// <param name="DeletedAt">The deletion time, always empty for a visible row.</param>
/// <param name="CreatedBy">The creating user.</param>
/// <param name="UpdatedBy">The last updating user.</param>
/// <param name="DeletedBy">The deleting user, always empty for a visible row.</param>
/// <param name="ConfigurationSnapshot">The configuration snapshot of a configured product.</param>
/// <param name="LaborCost">The labor cost (four decimals), omitted when the caller may not see costs.</param>
/// <param name="IsOptional">Whether the line is optional for the customer.</param>
/// <param name="IsSelected">Whether the optional line is selected.</param>
public sealed record QuoteItemDto(
    Guid Id,
    Guid QuoteId,
    Guid? ProductId,
    string Description,
    [property: FixedScaleDecimal(4)] decimal Quantity,
    [property: FixedScaleDecimal(4)] decimal UnitPrice,
    [property: FixedScaleDecimal(2)] decimal TaxRate,
    [property: FixedScaleDecimal(2)] decimal DiscountPercentage,
    [property: FixedScaleDecimal(2)] decimal LineTotal,
    DateTime? CreatedAt,
    DateTime? UpdatedAt,
    Guid? TenantId,
    Guid? TaxCodeId,
    [property: FixedScaleDecimal(4), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] decimal? CostPrice,
    [property: FixedScaleDecimal(2), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] decimal? MarginPercentage,
    string Uom,
    string? Notes,
    DateTime? DeletedAt,
    Guid? CreatedBy,
    Guid? UpdatedBy,
    Guid? DeletedBy,
    JsonElement? ConfigurationSnapshot,
    [property: FixedScaleDecimal(4), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] decimal? LaborCost,
    bool IsOptional,
    bool IsSelected);
