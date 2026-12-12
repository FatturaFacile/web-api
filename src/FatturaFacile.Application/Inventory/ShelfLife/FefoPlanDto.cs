// <copyright file="FefoPlanDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Application.Inventory.ShelfLife;

/// <summary>
/// The plan that serves a quantity of an item first expired first out (or first in first out), for a customer.
/// </summary>
/// <param name="Strategy">The picking strategy: "fefo", "fifo" or "lifo".</param>
/// <param name="Requirement">The minimum residual shelf life that was applied.</param>
/// <param name="ReferenceDate">The day the residual shelf life was measured at.</param>
/// <param name="Requested">The quantity that was asked (four decimals).</param>
/// <param name="Allocated">The quantity the plan covers (four decimals).</param>
/// <param name="Shortage">The quantity the plan cannot cover (four decimals).</param>
/// <param name="Lines">The stops of the plan, in picking order.</param>
/// <param name="Shortfall">Why the plan is short, or <see langword="null"/> when it covers the request.</param>
public sealed record FefoPlanDto(
    string Strategy,
    ShelfLifeRequirement Requirement,
    DateOnly ReferenceDate,
    string Requested,
    string Allocated,
    [property: JsonPropertyName("short")] string Shortage,
    IReadOnlyList<FefoPlanLineDto> Lines,
    FefoShortfallDto? Shortfall);
