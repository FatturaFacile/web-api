// <copyright file="UpdateAreaContactResultDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Application.Associations.MemberArea;

/// <summary>
/// Contact summary returned after updating contact details in the member area.
/// </summary>
/// <param name="Email">The updated email address.</param>
/// <param name="Phone">The updated phone number.</param>
public sealed record UpdateAreaContactResultDto(
    [property: JsonPropertyName("email")] string? Email,
    [property: JsonPropertyName("phone")] string? Phone);
