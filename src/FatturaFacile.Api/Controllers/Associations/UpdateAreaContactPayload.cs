// <copyright file="UpdateAreaContactPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;
using FatturaFacile.Application.Associations.MemberArea;

namespace FatturaFacile.Api.Controllers.Associations;

/// <summary>
/// Request payload for updating contact details in the association member area.
/// </summary>
/// <param name="Email">Optional email address.</param>
/// <param name="Phone">Optional phone number.</param>
/// <param name="Address">Optional structured address.</param>
public sealed record UpdateAreaContactPayload(
    [property: JsonPropertyName("email")] string? Email,
    [property: JsonPropertyName("phone")] string? Phone,
    [property: JsonPropertyName("address")] AreaAddressInput? Address);
