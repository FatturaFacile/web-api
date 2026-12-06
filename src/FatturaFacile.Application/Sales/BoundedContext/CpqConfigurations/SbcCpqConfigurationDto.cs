// <copyright file="SbcCpqConfigurationDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;
using FatturaFacile.Application.Responses;

namespace FatturaFacile.Application.Sales.BoundedContext.CpqConfigurations;

/// <summary>
/// A technical CPQ configuration, as the sales bounded context API returns it.
/// </summary>
/// <param name="Id">The identifier.</param>
/// <param name="TenantId">The tenant that owns the record.</param>
/// <param name="DossierId">The dossier identifier.</param>
/// <param name="QuoteId">The quote identifier.</param>
/// <param name="ConfigurationCode">The configuration code.</param>
/// <param name="ProductFamily">The product family.</param>
/// <param name="SelectedOptions">The selected options.</param>
/// <param name="CompatibilityRulesEvaluated">The compatibility rules evaluated.</param>
/// <param name="HasConstraintConflict">The has constraint conflict.</param>
/// <param name="ConflictMessages">The conflict messages.</param>
/// <param name="SuperBomItems">The super BOM items.</param>
/// <param name="RoutingOperations">The routing operations.</param>
/// <param name="TotalBomCost">The total BOM cost.</param>
/// <param name="ConfiguredListPrice">The configured list price.</param>
/// <param name="NetConfiguredPrice">The net configured price.</param>
/// <param name="CalculatedMarginPct">The calculated margin percentage.</param>
/// <param name="Currency">The currency.</param>
/// <param name="Status">The status.</param>
/// <param name="CreatedAt">The creation time.</param>
/// <param name="UpdatedAt">The time of the last change.</param>
public sealed record SbcCpqConfigurationDto(
    Guid Id,
    Guid? TenantId,
    Guid? DossierId,
    Guid? QuoteId,
    string ConfigurationCode,
    string ProductFamily,
    [property: JsonConverter(typeof(RawJsonStringConverter))] string? SelectedOptions,
    [property: JsonConverter(typeof(RawJsonStringConverter))] string? CompatibilityRulesEvaluated,
    bool HasConstraintConflict,
    [property: JsonConverter(typeof(RawJsonStringConverter))] string? ConflictMessages,
    [property: JsonConverter(typeof(RawJsonStringConverter))] string? SuperBomItems,
    [property: JsonConverter(typeof(RawJsonStringConverter))] string? RoutingOperations,
    [property: FixedScaleDecimal(2)] decimal TotalBomCost,
    [property: FixedScaleDecimal(2)] decimal ConfiguredListPrice,
    [property: FixedScaleDecimal(2)] decimal NetConfiguredPrice,
    [property: FixedScaleDecimal(2)] decimal CalculatedMarginPct,
    string Currency,
    string Status,
    DateTime? CreatedAt,
    DateTime? UpdatedAt);
