// <copyright file="DunningLog.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json.Nodes;

namespace FatturaFacile.Application.SubscriptionBilling.Common;

/// <summary>
/// The log of a dunning case: a JSON array with one entry per action.
/// </summary>
public static class DunningLog
{
    /// <summary>Appends an entry to a log.</summary>
    /// <param name="log">The log, as a JSON array.</param>
    /// <param name="at">The moment of the action.</param>
    /// <param name="action">The action.</param>
    /// <param name="fields">The other values of the entry.</param>
    /// <returns>The log with the entry.</returns>
    public static string Append(string log, DateTime at, string action, IReadOnlyDictionary<string, string?> fields)
    {
        ArgumentNullException.ThrowIfNull(log);
        ArgumentNullException.ThrowIfNull(fields);
        var entries = JsonNode.Parse(log) as JsonArray ?? [];
        var entry = new JsonObject
        {
            ["at"] = at.ToString("O", CultureInfo.InvariantCulture),
            ["action"] = action,
        };
        foreach (var (key, value) in fields)
        {
            entry[key] = value;
        }

        entries.Add(entry);
        return entries.ToJsonString();
    }
}
