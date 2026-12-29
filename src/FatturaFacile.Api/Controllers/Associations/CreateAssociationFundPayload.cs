// <copyright file="CreateAssociationFundPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Api.Controllers.Associations;

/// <summary>A new fund.</summary>
/// <param name="Code">The code.</param>
/// <param name="Name">The name.</param>
/// <param name="FundType">The kind.</param>
/// <param name="Description">The description.</param>
/// <param name="TargetAmount">The target.</param>
/// <param name="StartsOn">The first day.</param>
/// <param name="EndsOn">The last day.</param>
/// <param name="IsActive">Whether it is in use.</param>
public sealed record CreateAssociationFundPayload(
    [property: JsonPropertyName("code")] string? Code,
    [property: JsonPropertyName("name")] string? Name,
    [property: JsonPropertyName("fund_type")] string? FundType,
    [property: JsonPropertyName("description")] string? Description,
    [property: JsonPropertyName("target_amount")] decimal? TargetAmount,
    [property: JsonPropertyName("starts_on")] DateOnly? StartsOn,
    [property: JsonPropertyName("ends_on")] DateOnly? EndsOn,
    [property: JsonPropertyName("is_active")] bool? IsActive);
