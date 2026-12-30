// <copyright file="OaiConfigurationDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;

namespace FatturaFacile.Application.OpenApiInvoice;

/// <summary>A company configuration.</summary>
public sealed record OaiConfigurationDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the country.</summary>
    public string Country { get; init; } = string.Empty;

    /// <summary>Gets the fiscal identifier.</summary>
    public string FiscalId { get; init; } = string.Empty;

    /// <summary>Gets the identifier at the service.</summary>
    public string? RemoteId { get; init; }

    /// <summary>Gets the VAT identifier.</summary>
    public string? VatId { get; init; }

    /// <summary>Gets the name.</summary>
    public string Name { get; init; } = string.Empty;

    /// <summary>Gets the e-mail.</summary>
    public string Email { get; init; } = string.Empty;

    /// <summary>Gets a value indicating whether the registration is active.</summary>
    public bool Active { get; init; }

    /// <summary>Gets the feature flags.</summary>
    public JsonElement? Flags { get; init; }

    /// <summary>Gets the address.</summary>
    public JsonElement? Address { get; init; }

    /// <summary>Gets the stores.</summary>
    public JsonElement? Stores { get; init; }

    /// <summary>Gets the callback bindings.</summary>
    public JsonElement? ApiConfigurations { get; init; }

    /// <summary>Gets the tax code of the receipt authentication.</summary>
    public string? ReceiptsTaxCode { get; init; }

    /// <summary>Gets the Annuaire registration.</summary>
    public JsonElement? Annuaire { get; init; }

    /// <summary>Gets when the callbacks were bound.</summary>
    public DateTime? WebhooksRegisteredAt { get; init; }

    /// <summary>Gets when the row was mirrored.</summary>
    public DateTime? LastSyncedAt { get; init; }
}
