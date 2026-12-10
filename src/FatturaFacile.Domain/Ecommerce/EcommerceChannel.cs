// <copyright file="EcommerceChannel.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Ecommerce;

/// <summary>
/// A connection to an online shop (table "ecommerce_channels"). The credentials and the webhook secret are stored
/// protected; the settings and the summary of the last order pull are JSON documents.
/// </summary>
/// <param name="name">The name, unique in the company.</param>
/// <param name="driver">The platform driver.</param>
/// <param name="protectedCredentials">The protected credentials.</param>
public sealed class EcommerceChannel(string name, string driver, string protectedCredentials) : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Longest name.</summary>
    public const int NameMaxLength = 100;

    /// <summary>Longest driver name.</summary>
    public const int DriverMaxLength = 30;

    /// <summary>Longest API URL.</summary>
    public const int ApiUrlMaxLength = 255;

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets the name.</summary>
    public string Name { get; private set; } = CatalogText.Required(name, NameMaxLength, nameof(name));

    /// <summary>Gets the platform driver.</summary>
    public string Driver { get; private set; } = CatalogText.Required(driver, DriverMaxLength, nameof(driver));

    /// <summary>Gets the root URL of the shop API.</summary>
    public string? ApiUrl { get; private set; }

    /// <summary>Gets the protected credentials (a protected JSON object).</summary>
    public string ProtectedCredentials { get; private set; } = protectedCredentials ?? throw new ArgumentNullException(nameof(protectedCredentials));

    /// <summary>Gets the protected secret that signs the webhooks of the shop.</summary>
    public string? ProtectedWebhookSecret { get; private set; }

    /// <summary>Gets a value indicating whether the channel is in use.</summary>
    public bool IsActive { get; private set; } = true;

    /// <summary>Gets a value indicating whether the stock is pushed to the shop.</summary>
    public bool SyncStockEnabled { get; private set; } = true;

    /// <summary>Gets a value indicating whether the orders of the shop are imported.</summary>
    public bool SyncOrdersEnabled { get; private set; } = true;

    /// <summary>Gets the moment of the last successful order pull.</summary>
    public DateTime? LastSyncAt { get; private set; }

    /// <summary>Gets the settings (order status map, currency, location, API version), as a JSON object.</summary>
    public string? SettingsJson { get; private set; }

    /// <summary>Gets the outcome of the last order pull, as a JSON object.</summary>
    public string? LastSyncSummaryJson { get; private set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>Renames the channel.</summary>
    /// <param name="newName">The name.</param>
    public void Rename(string newName) => Name = CatalogText.Required(newName, NameMaxLength, nameof(newName));

    /// <summary>Changes the platform driver.</summary>
    /// <param name="newDriver">The driver.</param>
    public void ChangeDriver(string newDriver) => Driver = CatalogText.Required(newDriver, DriverMaxLength, nameof(newDriver));

    /// <summary>Sets the root URL of the shop API.</summary>
    /// <param name="url">The URL, or null.</param>
    public void SetApiUrl(string? url) => ApiUrl = CatalogText.Optional(url, ApiUrlMaxLength, nameof(url));

    /// <summary>Replaces the protected credentials.</summary>
    /// <param name="protectedValue">The protected credentials.</param>
    /// <exception cref="ArgumentNullException">The value is null.</exception>
    public void SetProtectedCredentials(string protectedValue) =>
        ProtectedCredentials = protectedValue ?? throw new ArgumentNullException(nameof(protectedValue));

    /// <summary>Replaces the protected webhook secret.</summary>
    /// <param name="protectedValue">The protected secret, or null.</param>
    public void SetProtectedWebhookSecret(string? protectedValue) => ProtectedWebhookSecret = protectedValue;

    /// <summary>Sets the switches of the channel.</summary>
    /// <param name="isActive">Whether the channel is in use.</param>
    /// <param name="syncStock">Whether the stock is pushed.</param>
    /// <param name="syncOrders">Whether the orders are imported.</param>
    public void SetSwitches(bool isActive, bool syncStock, bool syncOrders)
    {
        IsActive = isActive;
        SyncStockEnabled = syncStock;
        SyncOrdersEnabled = syncOrders;
    }

    /// <summary>Replaces the settings.</summary>
    /// <param name="json">The settings, as a JSON object, or null.</param>
    public void SetSettingsJson(string? json) => SettingsJson = json;

    /// <summary>Records the outcome of an order pull.</summary>
    /// <param name="summaryJson">The summary, as a JSON object.</param>
    /// <param name="syncedAt">The moment to remember as the last successful pull, or null to keep the previous one.</param>
    /// <exception cref="ArgumentNullException">The summary is null.</exception>
    public void RecordSync(string summaryJson, DateTime? syncedAt)
    {
        LastSyncSummaryJson = summaryJson ?? throw new ArgumentNullException(nameof(summaryJson));
        if (syncedAt is not null)
        {
            LastSyncAt = syncedAt;
        }
    }
}
