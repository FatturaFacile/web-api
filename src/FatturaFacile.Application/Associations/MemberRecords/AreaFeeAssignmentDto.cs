// <copyright file="AreaFeeAssignmentDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Application.Associations.MemberRecords;

/// <summary>A fee owed by a member.</summary>
/// <param name="Id">The identifier.</param>
/// <param name="Description">The description.</param>
/// <param name="StartsOn">The first day.</param>
/// <param name="EndsOn">The last day.</param>
/// <param name="GrossAmount">The gross amount.</param>
/// <param name="DiscountAmount">The discount.</param>
/// <param name="NetAmount">The net amount.</param>
/// <param name="LessonsRemaining">The remaining lessons.</param>
/// <param name="Status">The status.</param>
/// <param name="Instalments">The instalments.</param>
public sealed record AreaFeeAssignmentDto(
    [property: JsonPropertyName("id")] Guid Id,
    [property: JsonPropertyName("description")] string Description,
    [property: JsonPropertyName("starts_on")] DateOnly StartsOn,
    [property: JsonPropertyName("ends_on")] DateOnly? EndsOn,
    [property: JsonPropertyName("gross_amount")] decimal GrossAmount,
    [property: JsonPropertyName("discount_amount")] decimal DiscountAmount,
    [property: JsonPropertyName("net_amount")] decimal NetAmount,
    [property: JsonPropertyName("lessons_remaining")] int? LessonsRemaining,
    [property: JsonPropertyName("status")] string Status,
    [property: JsonPropertyName("instalments")] IReadOnlyList<AreaFeeInstalmentDto> Instalments);
