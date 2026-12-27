// <copyright file="ApiDocumentationPage.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using FatturaFacile.Api.Integrations;

namespace FatturaFacile.Api.Documentation;

/// <summary>
/// Renders the OpenAPI document as a script-free HTML reference page, so it works under the locked-down content security
/// policy of the API and loads nothing from third parties.
/// </summary>
/// <param name="specifications">The OpenAPI documents.</param>
public sealed class ApiDocumentationPage(OpenApiSpecProvider specifications)
{
    private Tuple<string, string>? _page;

    /// <summary>
    /// Builds the HTML reference of an OpenAPI JSON document.
    /// </summary>
    /// <param name="document">The UTF-8 JSON document.</param>
    /// <returns>The page.</returns>
    public static string Render(ReadOnlyMemory<byte> document)
    {
        using var json = JsonDocument.Parse(document);
        var groups = new SortedDictionary<string, List<string>>(StringComparer.OrdinalIgnoreCase);
        if (json.RootElement.TryGetProperty("paths", out var paths))
        {
            using var entries = paths.EnumerateObject();
            foreach (var path in entries)
            {
                AddPath(groups, path);
            }
        }

        var html = new StringBuilder("<!DOCTYPE html><html lang=\"en\"><head><meta charset=\"utf-8\"><title>FatturaFacile API Documentation</title></head><body>")
            .Append("<h1>FatturaFacile API Documentation</h1><p><a href=\"/docs\">OpenAPI document (JSON)</a></p>");
        foreach (var (tag, operations) in groups)
        {
            _ = html.Append("<details><summary>").Append(Encode(tag)).Append("</summary><ul>");
            foreach (var operation in operations)
            {
                _ = html.Append(operation);
            }

            _ = html.Append("</ul></details>");
        }

        return html.Append("</body></html>").ToString();
    }

    /// <summary>
    /// Gets the page of the running API, rendered once per document version.
    /// </summary>
    /// <param name="cancellationToken">The token of the wait.</param>
    /// <returns>The HTML page.</returns>
    public async Task<string> GetAsync(CancellationToken cancellationToken)
    {
        var file = await specifications.GetAsync(yaml: false, cancellationToken).ConfigureAwait(false);
        var cached = Volatile.Read(ref _page);
        if (cached is null || !string.Equals(cached.Item1, file.ETag, StringComparison.Ordinal))
        {
            cached = Tuple.Create(file.ETag, Render(file.Content));
            Volatile.Write(ref _page, cached);
        }

        return cached.Item2;
    }

    private static void AddPath(SortedDictionary<string, List<string>> groups, JsonProperty path)
    {
        using var members = path.Value.EnumerateObject();
        foreach (var operation in members.Where(member => member.Value.ValueKind == JsonValueKind.Object))
        {
            AddOperation(groups, path.Name, operation);
        }
    }

    private static void AddOperation(SortedDictionary<string, List<string>> groups, string path, JsonProperty operation)
    {
        var tag = operation.Value.TryGetProperty("tags", out var tags) && tags.GetArrayLength() > 0 ? tags[0].GetString() ?? "Other" : "Other";
        var summary = operation.Value.TryGetProperty("summary", out var text) ? text.GetString() : null;
        if (!groups.TryGetValue(tag, out var operations))
        {
            groups[tag] = operations = [];
        }

        operations.Add($"<li><code>{Encode(operation.Name.ToUpperInvariant())} {Encode(path)}</code> {Encode(summary ?? string.Empty)}</li>");
    }

    private static string Encode(string value) => HtmlEncoder.Default.Encode(value);
}
