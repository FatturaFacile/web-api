// <copyright file="RequestAuthorizationPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Api.Controllers.Associations;

/// <summary>An authorization to ask for.</summary>
/// <param name="Title">The title.</param>
/// <param name="Body">The text.</param>
/// <param name="ValidUntil">The last day.</param>
public sealed record RequestAuthorizationPayload(
    [property: JsonPropertyName("title")] string? Title,
    [property: JsonPropertyName("body")] string? Body,
    [property: JsonPropertyName("valid_until")] DateOnly? ValidUntil);
