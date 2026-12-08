// <copyright file="ItalianVatPurchaseBasisLine.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Application.ItalianVat.Receipts;

/// <summary>
/// The purchases of goods for resale at one rate, used as the key of the ventilation.
/// </summary>
/// <param name="Rate">The VAT rate.</param>
/// <param name="Amount">The gross purchases.</param>
/// <param name="Nature">The nature of purchases without VAT.</param>
public sealed record ItalianVatPurchaseBasisLine(
    [property: JsonPropertyName("rate")] decimal? Rate,
    [property: JsonPropertyName("amount")] decimal? Amount,
    [property: JsonPropertyName("nature")] string? Nature = null);
