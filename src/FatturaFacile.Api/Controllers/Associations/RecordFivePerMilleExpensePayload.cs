// <copyright file="RecordFivePerMilleExpensePayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Api.Controllers.Associations;

/// <summary>The body of an expense of the 5x1000.</summary>
/// <param name="CategoryId">The category.</param>
/// <param name="IncurredOn">The day.</param>
/// <param name="Description">The description.</param>
/// <param name="Amount">The amount.</param>
public sealed record RecordFivePerMilleExpensePayload(
    [property: JsonPropertyName("category_id")] Guid? CategoryId,
    [property: JsonPropertyName("incurred_on")] DateOnly? IncurredOn,
    [property: JsonPropertyName("description")] string? Description,
    [property: JsonPropertyName("amount"), JsonNumberHandling(JsonNumberHandling.AllowReadingFromString)] decimal? Amount);
