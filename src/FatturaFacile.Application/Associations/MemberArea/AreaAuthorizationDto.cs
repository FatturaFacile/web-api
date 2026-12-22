// <copyright file="AreaAuthorizationDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Application.Associations.MemberArea;

/// <summary>
/// Minor authorization record returned to a guardian in the member area.
/// </summary>
/// <param name="Id">The authorization identifier.</param>
/// <param name="MinorMemberId">The minor member identifier.</param>
/// <param name="Title">The authorization title.</param>
/// <param name="Body">The authorization body text.</param>
/// <param name="Status">The status ("pending", "signed", "revoked").</param>
/// <param name="ValidUntil">Optional expiration date.</param>
/// <param name="SignedAt">Optional signing timestamp.</param>
/// <param name="SignedName">Optional typed signature name.</param>
/// <param name="RevokedAt">Optional revocation timestamp.</param>
public sealed record AreaAuthorizationDto(
    [property: JsonPropertyName("id")] Guid Id,
    [property: JsonPropertyName("minor_member_id")] Guid MinorMemberId,
    [property: JsonPropertyName("title")] string Title,
    [property: JsonPropertyName("body")] string Body,
    [property: JsonPropertyName("status")] string Status,
    [property: JsonPropertyName("valid_until")] DateOnly? ValidUntil,
    [property: JsonPropertyName("signed_at")] DateTime? SignedAt,
    [property: JsonPropertyName("signed_name")] string? SignedName,
    [property: JsonPropertyName("revoked_at")] DateTime? RevokedAt);
