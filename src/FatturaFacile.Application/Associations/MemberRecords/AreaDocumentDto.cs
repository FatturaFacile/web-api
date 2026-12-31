// <copyright file="AreaDocumentDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Application.Associations.MemberRecords;

/// <summary>A document shared with a member.</summary>
/// <param name="Id">The identifier.</param>
/// <param name="Title">The title.</param>
/// <param name="Category">The category.</param>
/// <param name="OriginalName">The file name.</param>
/// <param name="MimeType">The MIME type.</param>
/// <param name="Size">The size.</param>
/// <param name="ExpiresOn">The expiry date.</param>
public sealed record AreaDocumentDto(
    [property: JsonPropertyName("id")] Guid Id,
    [property: JsonPropertyName("title")] string Title,
    [property: JsonPropertyName("category")] string Category,
    [property: JsonPropertyName("original_name")] string OriginalName,
    [property: JsonPropertyName("mime_type")] string? MimeType,
    [property: JsonPropertyName("size")] long Size,
    [property: JsonPropertyName("expires_on")] DateOnly? ExpiresOn);
