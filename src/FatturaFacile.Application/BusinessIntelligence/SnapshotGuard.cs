// <copyright file="SnapshotGuard.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Nodes;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Analytics;
using FatturaFacile.Application.Analytics.Semantic;
using FatturaFacile.Domain.BusinessIntelligence;
using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.BusinessIntelligence;

/// <summary>
/// A snapshot holds figures, so reading it needs more than access to its source: the reader must be able to read the
/// datasets it was taken from and every company it covers.
/// </summary>
/// <param name="catalog">The semantic catalog.</param>
/// <param name="companies">The company scope.</param>
/// <param name="failures">The failure texts.</param>
public sealed class SnapshotGuard(SemanticCatalog catalog, ICompanyBranchProvider companies, BiFailureText failures)
{
    /// <summary>The figures the caller may see; widgets over unreadable datasets carry an error instead.</summary>
    /// <param name="snapshot">The snapshot.</param>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>The payload as JSON, or none for a failed snapshot without figures.</returns>
    public Task<string?> ReadAsync(BiSnapshot snapshot, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(snapshot);
        return ReadCoreAsync(snapshot.PayloadJson, cancellationToken);
    }

    private void RequireCompanies(JsonNode? covered)
    {
        if (companies.AllowedCompanyIds is not { } allowed)
        {
            return;
        }

        if (covered is not JsonArray ids || ids.Any(id => !allowed.Contains(id!.GetValue<Guid>())))
        {
            throw BiErrors.AccessDenied();
        }
    }

    private async Task<string?> ReadCoreAsync(string? json, CancellationToken cancellationToken)
    {
        if (json is null)
        {
            return null;
        }

        var payload = JsonNode.Parse(json)!.AsObject();
        RequireCompanies(payload["company_ids"]);
        _ = payload.Remove("company_ids");
        if (payload["result"] is JsonObject result)
        {
            await RequireReadableAsync(result, cancellationToken).ConfigureAwait(false);
        }

        if (payload["widgets"] is JsonArray widgets)
        {
            foreach (var widget in widgets.OfType<JsonObject>())
            {
                if (widget["result"] is JsonObject drawn)
                {
                    await HideUnreadableAsync(widget, drawn, cancellationToken).ConfigureAwait(false);
                }
            }
        }

        return payload.ToJsonString();
    }

    private async Task HideUnreadableAsync(JsonObject widget, JsonObject result, CancellationToken cancellationToken)
    {
        try
        {
            await RequireReadableAsync(result, cancellationToken).ConfigureAwait(false);
        }
        catch (DomainException failure)
        {
            widget["status"] = BiVocabulary.Error;
            widget["error"] = await failures.ForAsync(failure, cancellationToken).ConfigureAwait(false);
            widget["result"] = null;
            widget["pivot"] = null;
        }
    }

    private async Task RequireReadableAsync(JsonObject result, CancellationToken cancellationToken)
    {
        var (source, readable) = await catalog.ReadableAsync(result["meta"]!["dataset"]!.GetValue<string>(), cancellationToken).ConfigureAwait(false);
        if (readable.Measures.Count == source.Dataset.Measures.Count)
        {
            return;
        }

        // Some measures of the dataset are hidden from this reader: none of them, nor a calculation, may be shown.
        foreach (var column in result["columns"]!.AsArray())
        {
            var key = column!["key"]!.GetValue<string>().Split("__")[0];
            var calculated = column["calculated"]?.GetValue<bool>() == true;
            if (calculated || (source.Dataset.Measure(key) is not null && readable.Measure(key) is null))
            {
                throw AnalyticsErrors.DatasetForbidden();
            }
        }
    }
}
