// <copyright file="UpdateMinutesPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Api.Controllers.Associations;

/// <summary>The changes of draft minutes.</summary>
/// <param name="Title">The new title, unchanged when absent.</param>
/// <param name="Body">The new text, unchanged when absent.</param>
public sealed record UpdateMinutesPayload(
    [property: JsonPropertyName("title")] string? Title,
    [property: JsonPropertyName("body")] string? Body);
