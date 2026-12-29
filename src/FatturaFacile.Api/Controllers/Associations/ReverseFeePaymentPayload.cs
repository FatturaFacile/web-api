// <copyright file="ReverseFeePaymentPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Api.Controllers.Associations;

/// <summary>The body of a payment reversal.</summary>
/// <param name="Reason">The reason.</param>
/// <param name="ReversedOn">The accounting date.</param>
public sealed record ReverseFeePaymentPayload(
    [property: JsonPropertyName("reason")] string? Reason,
    [property: JsonPropertyName("reversed_on")] DateOnly? ReversedOn);
