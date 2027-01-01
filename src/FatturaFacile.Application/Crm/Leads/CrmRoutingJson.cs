// <copyright file="CrmRoutingJson.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;

namespace FatturaFacile.Application.Crm.Leads;

/// <summary>The stored form of the routing conditions and assignees.</summary>
public static class CrmRoutingJson
{
    private static readonly JsonSerializerOptions Options = new() { PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower };

    /// <summary>Writes conditions.</summary>
    /// <param name="conditions">The conditions.</param>
    /// <returns>The JSON, or null.</returns>
    public static string? Write(CrmRoutingConditions? conditions) => conditions is null ? null : JsonSerializer.Serialize(conditions, Options);

    /// <summary>Reads conditions.</summary>
    /// <param name="json">The JSON.</param>
    /// <returns>The conditions.</returns>
    public static CrmRoutingConditions Read(string? json) =>
        string.IsNullOrEmpty(json) ? new CrmRoutingConditions() : JsonSerializer.Deserialize<CrmRoutingConditions>(json, Options) ?? new CrmRoutingConditions();

    /// <summary>Reads the assignees.</summary>
    /// <param name="json">The JSON.</param>
    /// <returns>The user identifiers.</returns>
    public static IReadOnlyList<Guid> Users(string? json) => string.IsNullOrEmpty(json) ? [] : JsonSerializer.Deserialize<List<Guid>>(json) ?? [];
}
