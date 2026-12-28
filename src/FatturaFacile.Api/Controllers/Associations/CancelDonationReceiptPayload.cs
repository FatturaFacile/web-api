// <copyright file="CancelDonationReceiptPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Api.Controllers.Associations;

/// <summary>The body of a receipt cancellation.</summary>
/// <param name="Reason">Why.</param>
public sealed record CancelDonationReceiptPayload(
    [property: JsonPropertyName("reason")] string? Reason);
