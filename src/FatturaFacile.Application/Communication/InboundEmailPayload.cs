// <copyright file="InboundEmailPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Application.Communication;

/// <summary>The body of the inbound e-mail webhook.</summary>
public sealed class InboundEmailPayload
{
    /// <summary>Gets the address of the sender.</summary>
    [JsonPropertyName("from")]
    public string? From { get; init; }

    /// <summary>Gets the name of the sender.</summary>
    [JsonPropertyName("from_name")]
    public string? FromName { get; init; }

    /// <summary>Gets the subject.</summary>
    [JsonPropertyName("subject")]
    public string? Subject { get; init; }

    /// <summary>Gets the text.</summary>
    [JsonPropertyName("text")]
    public string? Text { get; init; }

    /// <summary>Gets when it was received.</summary>
    [JsonPropertyName("received_at")]
    public DateTimeOffset? ReceivedAt { get; init; }
}
