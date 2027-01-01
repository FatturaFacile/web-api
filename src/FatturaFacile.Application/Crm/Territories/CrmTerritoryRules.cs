// <copyright file="CrmTerritoryRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Domain.Crm;

namespace FatturaFacile.Application.Crm.Territories;

/// <summary>The stored form and the matching of territory criteria.</summary>
public static class CrmTerritoryRules
{
    private static readonly JsonSerializerOptions Options = new() { PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower };

    /// <summary>Writes criteria.</summary>
    /// <param name="criteria">The criteria.</param>
    /// <returns>The JSON, or null.</returns>
    public static string? Write(CrmTerritoryCriteria? criteria) => criteria is null ? null : JsonSerializer.Serialize(criteria, Options);

    /// <summary>Reads criteria.</summary>
    /// <param name="json">The JSON.</param>
    /// <returns>The criteria.</returns>
    public static CrmTerritoryCriteria Read(string? json) =>
        (string.IsNullOrEmpty(json) ? null : JsonSerializer.Deserialize<CrmTerritoryCriteria>(json, Options)) ?? new CrmTerritoryCriteria();

    /// <summary>Tells whether an account meets criteria.</summary>
    /// <param name="account">The account.</param>
    /// <param name="country">The country of its contact.</param>
    /// <param name="criteria">The criteria.</param>
    /// <returns>Whether it does.</returns>
    public static bool Matches(CrmAccount account, string? country, CrmTerritoryCriteria criteria)
    {
        ArgumentNullException.ThrowIfNull(account);
        ArgumentNullException.ThrowIfNull(criteria);
        return Accepts(criteria.Countries, country) && Accepts(criteria.Industries, account.Industry) && Accepts(criteria.Tiers, account.Tier);
    }

    private static bool Accepts(IReadOnlyList<string>? allowed, string? value) =>
        allowed is not { Count: > 0 } || (value is not null && allowed.Any(item => string.Equals(item.Trim(), value.Trim(), StringComparison.OrdinalIgnoreCase)));
}
