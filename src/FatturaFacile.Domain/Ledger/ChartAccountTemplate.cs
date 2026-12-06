// <copyright file="ChartAccountTemplate.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Ledger;

/// <summary>
/// A seeded standard chart of accounts (table "gl_coa_templates", Laravel "ChartAccountTemplate"): Swiss SME, Italian Civil
/// Code/OIC, French PCG, Spanish PGC, German SKR03 and SKR04. A row without tenant is shared by every tenant.
/// </summary>
/// <param name="key">The key of the template (for example "ch_kmu_pme"), unique among the global rows.</param>
public sealed class ChartAccountTemplate(string key) : BaseEnterpriseEntity, IGlobalRecordEntity
{
    /// <summary>
    /// The maximum length of the key, the standard, the country and the currency.
    /// </summary>
    public const int CodeMaxLength = 50;

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets the key of the template.
    /// </summary>
    public string Key { get; } = CatalogText.Required(key, CodeMaxLength, nameof(key));

    /// <summary>
    /// Gets the accounting standard the accounts belong to.
    /// </summary>
    public string Standard { get; private set; } = string.Empty;

    /// <summary>
    /// Gets the ISO country code.
    /// </summary>
    public string Country { get; private set; } = string.Empty;

    /// <summary>
    /// Gets the ISO currency code of the accounts.
    /// </summary>
    public string Currency { get; private set; } = string.Empty;

    /// <summary>
    /// Gets the localized texts (name, subtitle, statutory reference) as a JSON object keyed by language.
    /// </summary>
    public string TextsJson { get; private set; } = "{}";

    /// <summary>
    /// Gets the accounts of the template as a JSON array.
    /// </summary>
    public string NodesJson { get; private set; } = "[]";

    /// <summary>
    /// Gets the default cross-standard mappings as a JSON array, when the template has any.
    /// </summary>
    public string? DefaultMappingsJson { get; private set; }

    /// <summary>
    /// Gets a value indicating whether the template can be imported.
    /// </summary>
    public bool IsActive { get; private set; } = true;

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>
    /// Replaces the content of the template (Laravel "updateOrCreateGlobal").
    /// </summary>
    /// <param name="standard">The accounting standard.</param>
    /// <param name="country">The country.</param>
    /// <param name="currency">The currency.</param>
    /// <param name="textsJson">The localized texts.</param>
    /// <param name="nodesJson">The accounts.</param>
    /// <param name="defaultMappingsJson">The default mappings, or <see langword="null"/>.</param>
    /// <param name="isActive">Whether the template can be imported.</param>
    public void Refresh(string standard, string country, string currency, string textsJson, string nodesJson, string? defaultMappingsJson, bool isActive)
    {
        Standard = CatalogText.Required(standard, CodeMaxLength, nameof(standard));
        Country = CatalogText.Required(country, CodeMaxLength, nameof(country));
        Currency = CatalogText.Required(currency, CodeMaxLength, nameof(currency));
        TextsJson = CatalogText.Required(textsJson, int.MaxValue, nameof(textsJson));
        NodesJson = CatalogText.Required(nodesJson, int.MaxValue, nameof(nodesJson));
        DefaultMappingsJson = string.IsNullOrWhiteSpace(defaultMappingsJson) ? null : defaultMappingsJson;
        IsActive = isActive;
    }
}
