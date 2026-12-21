// <copyright file="VerifyAssociationAccessPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Api.Controllers.Associations;

/// <summary>
/// Request payload for POST /api/v1/association-access/verify.
/// </summary>
/// <param name="Credential">The presented QR payload or badge UID.</param>
/// <param name="Direction">Optional direction override ("in" or "out").</param>
public sealed record VerifyAssociationAccessPayload(
    [property: JsonPropertyName("credential")] string Credential,
    [property: JsonPropertyName("direction")] string? Direction);
