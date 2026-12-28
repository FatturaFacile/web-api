// <copyright file="TicketTypePayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Api.Controllers.Associations;

/// <summary>The body of a ticket type.</summary>
/// <param name="Name">The name.</param>
/// <param name="Price">The price.</param>
/// <param name="Quantity">The tickets of this type.</param>
public sealed record TicketTypePayload(
    [property: JsonPropertyName("name")] string? Name,
    [property: JsonPropertyName("price"), JsonNumberHandling(JsonNumberHandling.AllowReadingFromString)] decimal? Price,
    [property: JsonPropertyName("quantity")] int? Quantity);
