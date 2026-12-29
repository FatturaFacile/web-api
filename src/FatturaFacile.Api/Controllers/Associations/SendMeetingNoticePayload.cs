// <copyright file="SendMeetingNoticePayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Api.Controllers.Associations;

/// <summary>The send of a notice.</summary>
/// <param name="Channel">The channel.</param>
/// <param name="Mode">All, unreached or selected.</param>
/// <param name="MemberIds">The selection.</param>
public sealed record SendMeetingNoticePayload(
    [property: JsonPropertyName("channel")] string? Channel,
    [property: JsonPropertyName("mode")] string? Mode,
    [property: JsonPropertyName("member_ids")] IReadOnlyList<Guid>? MemberIds);
