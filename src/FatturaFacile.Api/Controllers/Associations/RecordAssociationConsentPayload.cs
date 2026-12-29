// <copyright file="RecordAssociationConsentPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Api.Controllers.Associations;

/// <summary>A consent to record.</summary>
/// <param name="MemberId">The person.</param>
/// <param name="ContactId">The contact.</param>
/// <param name="ActivityId">The activity.</param>
/// <param name="Purpose">The purpose.</param>
/// <param name="Method">How it was collected.</param>
/// <param name="TextVersion">The version of the text shown.</param>
/// <param name="Proof">The proof.</param>
/// <param name="GivenAt">When it was given.</param>
public sealed record RecordAssociationConsentPayload(
    [property: JsonPropertyName("member_id")] Guid? MemberId,
    [property: JsonPropertyName("contact_id")] Guid? ContactId,
    [property: JsonPropertyName("activity_id")] Guid? ActivityId,
    [property: JsonPropertyName("purpose")] string? Purpose,
    [property: JsonPropertyName("method")] string? Method,
    [property: JsonPropertyName("text_version")] string? TextVersion,
    [property: JsonPropertyName("proof")] string? Proof,
    [property: JsonPropertyName("given_at")] DateTimeOffset? GivenAt);
