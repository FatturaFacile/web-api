// <copyright file="ChartTemplateSummaryDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Ledger.Templates;

/// <summary>
/// A chart template in the list of the templates that can be imported.
/// </summary>
/// <param name="Key">The template key.</param>
/// <param name="Standard">The accounting standard.</param>
/// <param name="Name">The localized name.</param>
/// <param name="Subtitle">The localized subtitle.</param>
/// <param name="StatutoryReference">The localized statutory reference.</param>
/// <param name="Country">The country.</param>
/// <param name="Currency">The currency.</param>
/// <param name="AccountCount">The number of accounts of the template.</param>
/// <param name="DefaultMappingsCount">The number of default mappings of the template.</param>
/// <param name="Classes">The localized account classes (none are defined yet).</param>
/// <param name="Accounts">The number of accounts of the template (alias of <paramref name="AccountCount"/>).</param>
public sealed record ChartTemplateSummaryDto(
    string Key,
    string Standard,
    string Name,
    string Subtitle,
    string StatutoryReference,
    string Country,
    string Currency,
    int AccountCount,
    int DefaultMappingsCount,
    IReadOnlyList<string> Classes,
    int Accounts);
