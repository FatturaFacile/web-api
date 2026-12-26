// <copyright file="RegistrySearchRequest.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.MasterData;

/// <summary>A registry search.</summary>
/// <param name="Term">The normalized term.</param>
/// <param name="QueryType">"swiss_uid", "vat", "tax_code" or "company_name".</param>
/// <param name="Scope">"ch", "it" or "eu".</param>
/// <param name="Country">The country, if given.</param>
/// <param name="Canton">The canton, if given.</param>
/// <param name="Limit">The most results wanted.</param>
public sealed record RegistrySearchRequest(string Term, string QueryType, string Scope, string? Country, string? Canton, int Limit);
