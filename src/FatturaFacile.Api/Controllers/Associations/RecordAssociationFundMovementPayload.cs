// <copyright file="RecordAssociationFundMovementPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Api.Controllers.Associations;

/// <summary>A movement of a fund.</summary>
/// <param name="Direction">Inflow or outflow.</param>
/// <param name="Amount">The amount.</param>
/// <param name="MovedOn">The day.</param>
/// <param name="Description">The description.</param>
public sealed record RecordAssociationFundMovementPayload(
    [property: JsonPropertyName("direction")] string? Direction,
    [property: JsonPropertyName("amount")] decimal? Amount,
    [property: JsonPropertyName("moved_on")] DateOnly? MovedOn,
    [property: JsonPropertyName("description")] string? Description);
