// <copyright file="EbillTransitionNote.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;

namespace FatturaFacile.Application.SwissEbill.Transmissions;

/// <summary>
/// The optional data of a status change.
/// </summary>
public sealed record EbillTransitionNote
{
    /// <summary>Gets the data of the event.</summary>
    public IReadOnlyDictionary<string, JsonElement>? Details { get; init; }

    /// <summary>Gets the type of the event, the status when not given.</summary>
    public string? EventType { get; init; }

    /// <summary>Gets when it happened, now when not given.</summary>
    public DateTime? At { get; init; }

    /// <summary>Gets the identifier of the gateway notification.</summary>
    public string? GatewayEventId { get; init; }
}
