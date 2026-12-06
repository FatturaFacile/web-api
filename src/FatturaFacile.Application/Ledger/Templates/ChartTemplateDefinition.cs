// <copyright file="ChartTemplateDefinition.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Ledger.Templates;

/// <summary>
/// A chart template read from its stored JSON.
/// </summary>
/// <param name="Key">The template key.</param>
/// <param name="Standard">The accounting standard.</param>
/// <param name="Country">The country.</param>
/// <param name="Currency">The currency.</param>
/// <param name="Texts">The texts by language (it, en, de, fr).</param>
/// <param name="Nodes">The accounts, parents before children.</param>
/// <param name="DefaultMappings">The default cross-standard mappings.</param>
public sealed record ChartTemplateDefinition(
    string Key,
    string Standard,
    string Country,
    string Currency,
    IReadOnlyDictionary<string, ChartTemplateText> Texts,
    IReadOnlyList<ChartTemplateNode> Nodes,
    IReadOnlyList<ChartTemplateMapping> DefaultMappings);
