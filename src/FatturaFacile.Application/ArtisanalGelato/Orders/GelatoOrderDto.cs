// <copyright file="GelatoOrderDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Application.ArtisanalGelato.Orders;

/// <summary>
/// Gelato pre-order DTO matching Laravel's "GelatoOrderResource".
/// </summary>
public sealed record GelatoOrderDto
{
    /// <summary>Gets or initializes the identifier.</summary>
    [JsonPropertyName("id")]
    public Guid Id { get; init; }

    /// <summary>Gets or initializes the order number.</summary>
    [JsonPropertyName("order_number")]
    public string OrderNumber { get; init; } = string.Empty;

    /// <summary>Gets or initializes the order kind ("praline_box", "gelato_cake", "takeaway_tub").</summary>
    [JsonPropertyName("kind")]
    public string Kind { get; init; } = string.Empty;

    /// <summary>Gets or initializes the customer name.</summary>
    [JsonPropertyName("customer_name")]
    public string CustomerName { get; init; } = string.Empty;

    /// <summary>Gets or initializes the customer phone number.</summary>
    [JsonPropertyName("customer_phone")]
    public string? CustomerPhone { get; init; }

    /// <summary>Gets or initializes the order components.</summary>
    [JsonPropertyName("components")]
    public IReadOnlyList<GelatoOrderComponentDto> Components { get; init; } = [];

    /// <summary>Gets or initializes the total selling price.</summary>
    [JsonPropertyName("total_price")]
    public decimal TotalPrice { get; init; }

    /// <summary>Gets or initializes the computed component cost.</summary>
    [JsonPropertyName("component_cost")]
    public decimal ComponentCost { get; init; }

    /// <summary>Gets or initializes the order status.</summary>
    [JsonPropertyName("status")]
    public string Status { get; init; } = string.Empty;

    /// <summary>Gets or initializes the scheduled pickup timestamp.</summary>
    [JsonPropertyName("pickup_at")]
    public DateTime? PickupAt { get; init; }

    /// <summary>Gets or initializes the optional notes.</summary>
    [JsonPropertyName("notes")]
    public string? Notes { get; init; }
}
