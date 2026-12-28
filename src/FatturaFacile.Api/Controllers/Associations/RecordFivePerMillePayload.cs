// <copyright file="RecordFivePerMillePayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Api.Controllers.Associations;

/// <summary>The body of a 5x1000 allocation.</summary>
/// <param name="ReferenceYear">The reference year.</param>
/// <param name="ReceivedOn">The day.</param>
/// <param name="Amount">The amount.</param>
/// <param name="PaymentMethod">cash or bank.</param>
/// <param name="Notes">The notes.</param>
public sealed record RecordFivePerMillePayload(
    [property: JsonPropertyName("reference_year")] string? ReferenceYear,
    [property: JsonPropertyName("received_on")] DateOnly? ReceivedOn,
    [property: JsonPropertyName("amount"), JsonNumberHandling(JsonNumberHandling.AllowReadingFromString)] decimal? Amount,
    [property: JsonPropertyName("payment_method")] string? PaymentMethod,
    [property: JsonPropertyName("notes")] string? Notes);
