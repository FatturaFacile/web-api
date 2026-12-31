// <copyright file="ReceiveDataSubjectRequestPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Api.Controllers.Associations;

/// <summary>A request of a data subject to register.</summary>
/// <param name="Kind">The right exercised.</param>
/// <param name="MemberId">The person of the registry.</param>
/// <param name="RequesterName">The requester.</param>
/// <param name="RequesterContact">How to answer.</param>
/// <param name="Details">The details.</param>
/// <param name="ReceivedAt">When it arrived, now when omitted.</param>
public sealed record ReceiveDataSubjectRequestPayload(
    [property: JsonPropertyName("kind")] string? Kind,
    [property: JsonPropertyName("member_id")] Guid? MemberId,
    [property: JsonPropertyName("requester_name")] string? RequesterName,
    [property: JsonPropertyName("requester_contact")] string? RequesterContact,
    [property: JsonPropertyName("details")] string? Details,
    [property: JsonPropertyName("received_at")] DateTimeOffset? ReceivedAt);
