// <copyright file="CredentialDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Application.Associations.Credentials;

/// <summary>A QR code or badge of a person.</summary>
/// <param name="Id">The credential.</param>
/// <param name="MemberId">The person.</param>
/// <param name="Kind">qr or badge.</param>
/// <param name="ExpiresAt">When it stops working.</param>
/// <param name="CreatedAt">When it was issued.</param>
public sealed record CredentialDto(
    [property: JsonPropertyName("id")] Guid Id,
    [property: JsonPropertyName("member_id")] Guid MemberId,
    [property: JsonPropertyName("kind")] string Kind,
    [property: JsonPropertyName("expires_at")] DateTime? ExpiresAt,
    [property: JsonPropertyName("created_at")] DateTime? CreatedAt);
