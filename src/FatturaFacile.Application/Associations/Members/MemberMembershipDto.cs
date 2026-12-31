// <copyright file="MemberMembershipDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Application.Associations.Members;

/// <summary>A membership of a person.</summary>
/// <param name="Id">The membership.</param>
/// <param name="YearId">The year.</param>
/// <param name="MembershipTypeId">The type.</param>
/// <param name="Status">The status.</param>
/// <param name="CardNumber">The card.</param>
/// <param name="ValidFrom">The first day.</param>
/// <param name="ValidTo">The last day.</param>
public sealed record MemberMembershipDto(
    [property: JsonPropertyName("id")] Guid Id,
    [property: JsonPropertyName("year_id")] Guid YearId,
    [property: JsonPropertyName("membership_type_id")] Guid MembershipTypeId,
    [property: JsonPropertyName("status")] string Status,
    [property: JsonPropertyName("card_number")] string? CardNumber,
    [property: JsonPropertyName("valid_from")] DateOnly ValidFrom,
    [property: JsonPropertyName("valid_to")] DateOnly ValidTo);
