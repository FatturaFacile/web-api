// <copyright file="PagoPaTransferLine.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Application.PagoPa.Gateways;

/// <summary>The part of a payment that goes to one beneficiary.</summary>
/// <param name="Iban">The IBAN of the beneficiary.</param>
/// <param name="Label">The description of the transfer.</param>
/// <param name="Kind">The kind of beneficiary.</param>
/// <param name="AmountCents">The amount, in cents.</param>
public sealed record PagoPaTransferLine(
    [property: JsonPropertyName("iban")] string Iban,
    [property: JsonPropertyName("label")] string? Label,
    [property: JsonPropertyName("kind")] string Kind,
    [property: JsonPropertyName("amount_cents")] long AmountCents);
