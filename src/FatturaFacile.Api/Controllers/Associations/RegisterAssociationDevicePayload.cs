// <copyright file="RegisterAssociationDevicePayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Api.Controllers.Associations;

/// <summary>Request payload for registering a reader.</summary>
/// <param name="AreaId">The area.</param>
/// <param name="Name">The name.</param>
/// <param name="Direction">"in" (default), "out" or "both".</param>
public sealed record RegisterAssociationDevicePayload(
    [property: JsonPropertyName("area_id")] Guid? AreaId,
    [property: JsonPropertyName("name")] string? Name,
    [property: JsonPropertyName("direction")] string? Direction);
