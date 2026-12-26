// <copyright file="OaiStoreMirror.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Nodes;
using FatturaFacile.Domain.OpenApiInvoice;

namespace FatturaFacile.Application.OpenApiInvoice;

/// <summary>Applies a store answer of the service to the stores kept with a configuration.</summary>
public static class OaiStoreMirror
{
    /// <summary>Merges the answer into the matching store.</summary>
    /// <param name="row">The configuration.</param>
    /// <param name="storeId">The store at the service.</param>
    /// <param name="answer">The store as the service describes it.</param>
    public static void Apply(OaiCompanyConfiguration row, string storeId, JsonObject answer)
    {
        ArgumentNullException.ThrowIfNull(row);
        ArgumentNullException.ThrowIfNull(answer);
        if (string.IsNullOrWhiteSpace(row.StoresJson) || JsonNode.Parse(row.StoresJson) is not JsonArray stores)
        {
            return;
        }

        var found = false;
        foreach (var existing in stores.OfType<JsonObject>().Where(s => string.Equals(OaiText.Read(s, "store_id"), storeId, StringComparison.Ordinal)))
        {
            foreach (var (name, value) in answer)
            {
                existing[name] = value?.DeepClone();
            }

            found = true;
        }

        if (found)
        {
            row.StoresJson = stores.ToJsonString();
        }
    }
}
