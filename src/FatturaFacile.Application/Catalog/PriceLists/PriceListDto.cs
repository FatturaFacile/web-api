// <copyright file="PriceListDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;
using FatturaFacile.Application.Responses;

namespace FatturaFacile.Application.Catalog.PriceLists;

/// <summary>
/// A price list as exposed by the API: the stored attributes without "deleted_at", plus its items when they are
/// loaded (Laravel "CatalogResource" with the "items" relation).
/// </summary>
/// <param name="Id">The price list identifier.</param>
/// <param name="TenantId">The owning tenant.</param>
/// <param name="Name">The name.</param>
/// <param name="Currency">The ISO 4217 currency.</param>
/// <param name="IsDefault">Whether this is a default list.</param>
/// <param name="IsActive">Whether the list is enabled.</param>
/// <param name="ValidFrom">The first day of validity (UTC midnight).</param>
/// <param name="ValidTo">The last day of validity (UTC midnight).</param>
/// <param name="CreatedAt">The creation time.</param>
/// <param name="UpdatedAt">The last update time.</param>
/// <param name="ParentPriceListId">The parent list.</param>
/// <param name="PriceAdjustmentPercent">The adjustment applied to the parent prices, serialized with three decimals.</param>
/// <param name="CreatedBy">The creating user.</param>
/// <param name="UpdatedBy">The last updating user.</param>
/// <param name="DeletedBy">The deleting user, always empty for a visible row.</param>
/// <param name="Code">The code.</param>
/// <param name="Channel">The sales channel.</param>
/// <param name="RoundingMode">The rounding mode.</param>
/// <param name="Priority">The priority.</param>
/// <param name="Items">The items, omitted from the response when they are not loaded.</param>
public sealed record PriceListDto(
    Guid Id,
    Guid? TenantId,
    string Name,
    string Currency,
    bool IsDefault,
    bool IsActive,
    DateTime? ValidFrom,
    DateTime? ValidTo,
    DateTime? CreatedAt,
    DateTime? UpdatedAt,
    Guid? ParentPriceListId,
    [property: FixedScaleDecimal(3)] decimal? PriceAdjustmentPercent,
    Guid? CreatedBy,
    Guid? UpdatedBy,
    Guid? DeletedBy,
    string? Code,
    string Channel,
    string RoundingMode,
    int Priority,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] IReadOnlyList<PriceListItemDto>? Items = null);
