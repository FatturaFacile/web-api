// <copyright file="MemberDocumentDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Application.Associations.Members;

/// <summary>A document of a person.</summary>
/// <param name="Id">The document.</param>
/// <param name="MemberId">The person.</param>
/// <param name="Title">The title.</param>
/// <param name="Category">The category.</param>
/// <param name="OriginalName">The file name.</param>
/// <param name="MimeType">The media type.</param>
/// <param name="Size">The size in bytes.</param>
/// <param name="ExpiresOn">The expiry.</param>
/// <param name="VisibleToMember">Whether the member sees it.</param>
/// <param name="UploadedBy">Who uploaded it.</param>
/// <param name="CreatedAt">When it was uploaded.</param>
public sealed record MemberDocumentDto(
    [property: JsonPropertyName("id")] Guid Id,
    [property: JsonPropertyName("member_id")] Guid MemberId,
    [property: JsonPropertyName("title")] string Title,
    [property: JsonPropertyName("category")] string Category,
    [property: JsonPropertyName("original_name")] string OriginalName,
    [property: JsonPropertyName("mime_type")] string? MimeType,
    [property: JsonPropertyName("size")] long Size,
    [property: JsonPropertyName("expires_on")] DateOnly? ExpiresOn,
    [property: JsonPropertyName("visible_to_member")] bool VisibleToMember,
    [property: JsonPropertyName("uploaded_by")] Guid? UploadedBy,
    [property: JsonPropertyName("created_at")] DateTime? CreatedAt);
