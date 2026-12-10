// <copyright file="WebhookResultDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Application.Ecommerce.Webhooks;

/// <summary>
/// The answer to a webhook delivery: either the processing summary or the note that the delivery was received before.
/// </summary>
public sealed record WebhookResultDto
{
    /// <summary>Gets the answer to a delivery that was received before.</summary>
    public static WebhookResultDto Replay { get; } = new() { Replayed = true };

    /// <summary>Gets a value indicating whether the delivery was received before and ignored; only present when true.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? Replayed { get; init; }

    /// <summary>Gets the number of events the delivery carried.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int? Events { get; init; }

    /// <summary>Gets the number of orders that became sales orders.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int? Imported { get; init; }

    /// <summary>Gets the number of orders whose status changed.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int? Updated { get; init; }

    /// <summary>Gets the number of orders that were imported before and did not change.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int? Duplicates { get; init; }
}
