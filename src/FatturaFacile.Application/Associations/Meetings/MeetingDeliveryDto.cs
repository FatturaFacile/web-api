// <copyright file="MeetingDeliveryDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Application.Associations.Meetings;

/// <summary>One delivery of the notice.</summary>
/// <param name="Id">The identifier.</param>
/// <param name="SubjectType">What was delivered.</param>
/// <param name="SubjectId">The delivered record.</param>
/// <param name="MemberId">The person.</param>
/// <param name="Channel">The channel.</param>
/// <param name="Recipient">The address.</param>
/// <param name="Driver">The driver.</param>
/// <param name="Status">The outcome.</param>
/// <param name="ProviderReference">The reference of the provider.</param>
/// <param name="Error">The failure.</param>
/// <param name="SentBy">Who sent it.</param>
/// <param name="AttemptedAt">When it was attempted (UTC).</param>
public sealed record MeetingDeliveryDto(
    [property: JsonPropertyName("id")] Guid Id,
    [property: JsonPropertyName("subject_type")] string SubjectType,
    [property: JsonPropertyName("subject_id")] Guid SubjectId,
    [property: JsonPropertyName("member_id")] Guid MemberId,
    [property: JsonPropertyName("channel")] string Channel,
    [property: JsonPropertyName("recipient")] string? Recipient,
    [property: JsonPropertyName("driver")] string? Driver,
    [property: JsonPropertyName("status")] string Status,
    [property: JsonPropertyName("provider_reference")] string? ProviderReference,
    [property: JsonPropertyName("error")] string? Error,
    [property: JsonPropertyName("sent_by")] Guid? SentBy,
    [property: JsonPropertyName("attempted_at")] DateTime AttemptedAt);
