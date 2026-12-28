// <copyright file="CertificateDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Application.Associations.Certificates;

/// <summary>A medical certificate.</summary>
/// <param name="Id">The identifier.</param>
/// <param name="MemberId">The person.</param>
/// <param name="MemberName">The name of the person.</param>
/// <param name="DisciplineId">The discipline, every one when null.</param>
/// <param name="Kind">non_competitive or competitive.</param>
/// <param name="IssuedOn">The day of issue.</param>
/// <param name="ExpiresOn">The last day of validity.</param>
/// <param name="IsExpired">Whether the last day is past.</param>
/// <param name="HasFile">Whether a scan is stored.</param>
/// <param name="Physician">The physician.</param>
/// <param name="Notes">The notes.</param>
public sealed record CertificateDto(
    [property: JsonPropertyName("id")] Guid Id,
    [property: JsonPropertyName("member_id")] Guid MemberId,
    [property: JsonPropertyName("member_name")] string? MemberName,
    [property: JsonPropertyName("discipline_id")] Guid? DisciplineId,
    [property: JsonPropertyName("kind")] string Kind,
    [property: JsonPropertyName("issued_on")] DateOnly? IssuedOn,
    [property: JsonPropertyName("expires_on")] DateOnly ExpiresOn,
    [property: JsonPropertyName("is_expired")] bool IsExpired,
    [property: JsonPropertyName("has_file")] bool HasFile,
    [property: JsonPropertyName("physician")] string? Physician,
    [property: JsonPropertyName("notes")] string? Notes);
