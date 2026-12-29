// <copyright file="MeetingAttachmentDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Application.Associations.Meetings;

/// <summary>A document attached to the notice.</summary>
/// <param name="Id">The identifier.</param>
/// <param name="MeetingId">The meeting.</param>
/// <param name="OriginalName">The file name.</param>
/// <param name="MimeType">The MIME type.</param>
/// <param name="Size">The size in bytes.</param>
public sealed record MeetingAttachmentDto(
    [property: JsonPropertyName("id")] Guid Id,
    [property: JsonPropertyName("meeting_id")] Guid MeetingId,
    [property: JsonPropertyName("original_name")] string OriginalName,
    [property: JsonPropertyName("mime_type")] string? MimeType,
    [property: JsonPropertyName("size")] long Size);
