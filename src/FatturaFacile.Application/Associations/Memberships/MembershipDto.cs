// <copyright file="MembershipDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Application.Associations.Memberships;

/// <summary>A membership.</summary>
/// <param name="Id">The membership.</param>
/// <param name="MemberId">The person.</param>
/// <param name="YearId">The year.</param>
/// <param name="MembershipTypeId">The type.</param>
/// <param name="Status">The status.</param>
/// <param name="CardNumber">The card.</param>
/// <param name="IssuedOn">When the card was issued.</param>
/// <param name="ValidFrom">The first day.</param>
/// <param name="ValidTo">The last day.</param>
/// <param name="RenewedFromId">The previous membership.</param>
/// <param name="CeasedOn">When it ended early.</param>
/// <param name="StatusReason">Why the status changed.</param>
/// <param name="MembershipType">The code and name of the type.</param>
/// <param name="Year">The code and name of the year, on a single record.</param>
public sealed record MembershipDto(
    [property: JsonPropertyName("id")] Guid Id,
    [property: JsonPropertyName("member_id")] Guid MemberId,
    [property: JsonPropertyName("year_id")] Guid YearId,
    [property: JsonPropertyName("membership_type_id")] Guid MembershipTypeId,
    [property: JsonPropertyName("status")] string Status,
    [property: JsonPropertyName("card_number")] string? CardNumber,
    [property: JsonPropertyName("issued_on")] DateOnly? IssuedOn,
    [property: JsonPropertyName("valid_from")] DateOnly ValidFrom,
    [property: JsonPropertyName("valid_to")] DateOnly ValidTo,
    [property: JsonPropertyName("renewed_from_id")] Guid? RenewedFromId,
    [property: JsonPropertyName("ceased_on")] DateOnly? CeasedOn,
    [property: JsonPropertyName("status_reason")] string? StatusReason,
    [property: JsonPropertyName("membership_type")] MembershipReferenceDto? MembershipType,
    [property: JsonPropertyName("year")] MembershipReferenceDto? Year);
