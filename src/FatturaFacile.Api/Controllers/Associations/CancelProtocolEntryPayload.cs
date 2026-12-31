// <copyright file="CancelProtocolEntryPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Api.Controllers.Associations;

/// <summary>The body of a protocol cancellation.</summary>
/// <param name="Reason">Why.</param>
public sealed record CancelProtocolEntryPayload(
    [property: JsonPropertyName("reason")] string? Reason);
