// <copyright file="DiscountMatrixDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Application.SupplierCatalogs;

/// <summary>A discount rule.</summary>
/// <param name="Id">The id.</param>
/// <param name="SupplierId">The supplier id.</param>
/// <param name="RuleType">The rule type.</param>
/// <param name="Code">The code.</param>
/// <param name="Description">The description.</param>
/// <param name="Discount1">The discount1.</param>
/// <param name="Discount2">The discount2.</param>
/// <param name="Discount3">The discount3.</param>
/// <param name="NetOverridePrice">The net override price.</param>
/// <param name="MultiplierOverride">The multiplier override.</param>
/// <param name="ValidFrom">The valid from.</param>
/// <param name="ValidUntil">The valid until.</param>
/// <param name="Source">The source.</param>
/// <param name="IsActive">The is active.</param>
/// <param name="CreatedAt">The created at.</param>
public sealed record DiscountMatrixDto(
    Guid Id,
    Guid SupplierId,
    string RuleType,
    string Code,
    string? Description,
    [property: JsonPropertyName("discount_1")] decimal Discount1,
    [property: JsonPropertyName("discount_2")] decimal Discount2,
    [property: JsonPropertyName("discount_3")] decimal Discount3,
    decimal? NetOverridePrice,
    int? MultiplierOverride,
    DateOnly? ValidFrom,
    DateOnly? ValidUntil,
    string Source,
    bool IsActive,
    DateTime? CreatedAt);
