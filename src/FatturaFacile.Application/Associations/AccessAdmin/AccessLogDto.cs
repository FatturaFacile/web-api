// <copyright file="AccessLogDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Application.Associations.AccessAdmin;

/// <summary>One attempt at a reader.</summary>
/// <param name="Id">The identifier.</param>
/// <param name="DeviceId">The reader.</param>
/// <param name="AreaId">The area.</param>
/// <param name="MemberId">The member.</param>
/// <param name="CredentialId">The credential.</param>
/// <param name="Direction">The direction.</param>
/// <param name="Decision">The decision.</param>
/// <param name="ReasonCode">The reason.</param>
/// <param name="OccurredAt">When it happened.</param>
public sealed record AccessLogDto(
    [property: JsonPropertyName("id")] Guid Id,
    [property: JsonPropertyName("device_id")] Guid DeviceId,
    [property: JsonPropertyName("area_id")] Guid AreaId,
    [property: JsonPropertyName("member_id")] Guid? MemberId,
    [property: JsonPropertyName("credential_id")] Guid? CredentialId,
    [property: JsonPropertyName("direction")] string Direction,
    [property: JsonPropertyName("decision")] string Decision,
    [property: JsonPropertyName("reason_code")] string ReasonCode,
    [property: JsonPropertyName("occurred_at")] DateTime OccurredAt);
