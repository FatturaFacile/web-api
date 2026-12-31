// <copyright file="RegisterBadgePayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Api.Controllers.Associations;

/// <summary>A badge to register.</summary>
/// <param name="Uid">The badge identifier.</param>
/// <param name="ExpiresAt">When it stops working.</param>
public sealed record RegisterBadgePayload(
    [property: JsonPropertyName("uid")] string? Uid,
    [property: JsonPropertyName("expires_at")] DateTimeOffset? ExpiresAt);
