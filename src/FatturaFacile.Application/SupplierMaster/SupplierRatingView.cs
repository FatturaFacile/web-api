// <copyright file="SupplierRatingView.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using System.Text.Json.Serialization;

namespace FatturaFacile.Application.SupplierMaster;

/// <summary>The rating of a supplier as the screen reads it.</summary>
public sealed record SupplierRatingView
{
    /// <summary>Gets a value indicating whether there is data to rate.</summary>
    public required bool Rated { get; init; }

    /// <summary>Gets the snapshot.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public Guid? Id { get; init; }

    /// <summary>Gets when it was calculated.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public DateTime? CalculatedAt { get; init; }

    /// <summary>Gets what asked for it.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Trigger { get; init; }

    /// <summary>Gets the score.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public decimal? Score { get; init; }

    /// <summary>Gets the tier.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Tier { get; init; }

    /// <summary>Gets the components.</summary>
    public required VendorRatingComponents Components { get; init; }

    /// <summary>Gets the weights.</summary>
    public JsonElement? Weights { get; init; }

    /// <summary>Gets the sample.</summary>
    public JsonElement? Sample { get; init; }

    /// <summary>Gets the eligibility at order issue.</summary>
    public required PoEligibilityDto Eligibility { get; init; }
}
