// <copyright file="OaiStoreEventDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;

namespace FatturaFacile.Application.OpenApiInvoice;

/// <summary>A journaled store action.</summary>
public sealed record OaiStoreEventDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the identifier at the service.</summary>
    public string? RemoteId { get; init; }

    /// <summary>Gets the fiscal identifier.</summary>
    public string? FiscalId { get; init; }

    /// <summary>Gets the store.</summary>
    public string StoreId { get; init; } = string.Empty;

    /// <summary>Gets the serial number of the PEM.</summary>
    public string? PemSerial { get; init; }

    /// <summary>Gets the action.</summary>
    public string Action { get; init; } = string.Empty;

    /// <summary>Gets what was sent.</summary>
    public JsonElement? RequestData { get; init; }

    /// <summary>Gets what was answered.</summary>
    public JsonElement? Response { get; init; }

    /// <summary>Gets when it happened.</summary>
    public DateTime OccurredAt { get; init; }
}
