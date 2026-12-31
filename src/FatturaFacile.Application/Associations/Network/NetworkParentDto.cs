// <copyright file="NetworkParentDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Application.Associations.Network;

/// <summary>A parent body.</summary>
/// <param name="Id">The company.</param>
/// <param name="Name">Its name.</param>
public sealed record NetworkParentDto(
    [property: JsonPropertyName("id")] Guid Id,
    [property: JsonPropertyName("name")] string Name);
