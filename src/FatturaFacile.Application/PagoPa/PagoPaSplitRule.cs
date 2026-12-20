// <copyright file="PagoPaSplitRule.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Application.PagoPa;

/// <summary>A rule that sends part of a payment to a beneficiary.</summary>
/// <param name="Iban">The IBAN of the beneficiary.</param>
/// <param name="Label">The description of the transfer.</param>
/// <param name="Kind">The kind of beneficiary.</param>
/// <param name="Percentage">The share, in percent; empty when the amount is fixed or the beneficiary takes the rest.</param>
/// <param name="AmountCents">The fixed amount, in cents.</param>
public sealed record PagoPaSplitRule(
    [property: JsonPropertyName("iban")] string Iban,
    [property: JsonPropertyName("label")] string? Label,
    [property: JsonPropertyName("kind")] string Kind,
    [property: JsonPropertyName("percentage")] decimal? Percentage,
    [property: JsonPropertyName("amount_cents")] long? AmountCents);
