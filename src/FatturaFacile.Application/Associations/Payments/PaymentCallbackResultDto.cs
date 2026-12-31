// <copyright file="PaymentCallbackResultDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Application.Associations.Payments;

/// <summary>The outcome of a payment callback.</summary>
/// <param name="Status">The status of the payment link, or "ignored".</param>
public sealed record PaymentCallbackResultDto(
    [property: JsonPropertyName("status")] string Status);
