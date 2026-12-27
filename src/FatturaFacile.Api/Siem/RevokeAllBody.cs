// <copyright file="RevokeAllBody.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Api.Siem;

/// <summary>The body of a bulk revocation.</summary>
/// <param name="UserId">The account, for administrators.</param>
/// <param name="ExceptCurrent">Whether the current session stays (default).</param>
public sealed record RevokeAllBody(
    [property: JsonPropertyName("user_id")] Guid? UserId,
    [property: JsonPropertyName("except_current")] bool? ExceptCurrent);
