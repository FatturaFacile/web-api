// <copyright file="FefoItemPlanDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;

namespace FatturaFacile.Application.Inventory.ShelfLife;

/// <summary>
/// The plan of one item of an allocation: the item with the fields of its <see cref="FefoPlanDto"/>.
/// </summary>
/// <param name="StockItemId">The stock item.</param>
/// <param name="Sku">The SKU of the item.</param>
/// <param name="Name">The name of the item.</param>
/// <param name="Strategy">The picking strategy: "fefo", "fifo" or "lifo".</param>
/// <param name="Requirement">The minimum residual shelf life that was applied.</param>
/// <param name="ReferenceDate">The day the residual shelf life was measured at.</param>
/// <param name="Requested">The quantity that was asked (four decimals).</param>
/// <param name="Allocated">The quantity the plan covers (four decimals).</param>
/// <param name="Shortage">The quantity the plan cannot cover (four decimals).</param>
/// <param name="Lines">The stops of the plan, in picking order.</param>
/// <param name="Shortfall">Why the plan is short, if it is.</param>
[SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "A flat response contract that mirrors the Laravel resource field by field.")]
public sealed record FefoItemPlanDto(
    Guid StockItemId,
    string Sku,
    string Name,
    string Strategy,
    ShelfLifeRequirement Requirement,
    DateOnly ReferenceDate,
    string Requested,
    string Allocated,
    [property: JsonPropertyName("short")] string Shortage,
    IReadOnlyList<FefoPlanLineDto> Lines,
    FefoShortfallDto? Shortfall);
