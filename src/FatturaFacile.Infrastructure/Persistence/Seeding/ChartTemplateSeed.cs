// <copyright file="ChartTemplateSeed.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using System.Text.Json.Serialization;

namespace FatturaFacile.Infrastructure.Persistence.Seeding;

/// <summary>
/// A chart of accounts template as stored in the seed file "chart-templates.json" (the data of the Laravel
/// "ChartOfAccountTemplateSeeder"). The texts, the accounts and the default mappings are kept as raw JSON because they are
/// stored as JSON in the database.
/// </summary>
public sealed class ChartTemplateSeed
{
    /// <summary>
    /// Gets or sets the accounting standard.
    /// </summary>
    [JsonPropertyName("standard")]
    public string Standard { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the country.
    /// </summary>
    [JsonPropertyName("country")]
    public string Country { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the currency.
    /// </summary>
    [JsonPropertyName("currency")]
    public string Currency { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the localized texts by language.
    /// </summary>
    [JsonPropertyName("texts")]
    public JsonElement Texts { get; set; }

    /// <summary>
    /// Gets or sets the accounts.
    /// </summary>
    [JsonPropertyName("nodes")]
    public JsonElement Nodes { get; set; }

    /// <summary>
    /// Gets or sets the default cross-standard mappings; undefined when the template has none.
    /// </summary>
    [JsonPropertyName("default_mappings")]
    public JsonElement DefaultMappings { get; set; }
}
