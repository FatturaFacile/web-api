// <copyright file="RecordFeePaymentPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Api.Controllers.Associations;

/// <summary>The body of a fee payment.</summary>
/// <param name="Amount">The amount.</param>
/// <param name="PaidOn">The payment date.</param>
/// <param name="Method">The method.</param>
/// <param name="Reference">The external reference.</param>
/// <param name="ReceiptKind">simple or full.</param>
public sealed record RecordFeePaymentPayload(
    [property: JsonPropertyName("amount"), JsonNumberHandling(JsonNumberHandling.AllowReadingFromString)] decimal? Amount,
    [property: JsonPropertyName("paid_on")] DateOnly? PaidOn,
    [property: JsonPropertyName("method")] string? Method,
    [property: JsonPropertyName("reference")] string? Reference,
    [property: JsonPropertyName("receipt_kind")] string? ReceiptKind);
