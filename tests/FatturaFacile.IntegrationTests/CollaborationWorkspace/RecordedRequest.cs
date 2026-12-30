// <copyright file="RecordedRequest.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;

namespace FatturaFacile.IntegrationTests.CollaborationWorkspace;

/// <summary>A request as a scripted provider received it.</summary>
/// <param name="Method">The method.</param>
/// <param name="Address">The called address.</param>
/// <param name="Body">The body; empty when none was sent.</param>
/// <param name="Headers">The request headers by name.</param>
public sealed record RecordedRequest(HttpMethod Method, Uri Address, string Body, IReadOnlyDictionary<string, string> Headers)
{
    /// <summary>Gets the authorization header, or null.</summary>
    public string? Authorization => Headers.TryGetValue("Authorization", out var value) ? value : null;

    /// <summary>Gets the decoded path and query of the address.</summary>
    public string Target => Uri.UnescapeDataString(Address.AbsoluteUri);

    /// <summary>Reads the body as a JSON document.</summary>
    /// <returns>The root element.</returns>
    public JsonElement Json()
    {
        using var document = JsonDocument.Parse(Body);
        return document.RootElement.Clone();
    }

    /// <summary>Reads the body as a URL-encoded form.</summary>
    /// <returns>The fields.</returns>
    public IReadOnlyDictionary<string, string> Form() =>
        Body.Split('&', StringSplitOptions.RemoveEmptyEntries)
            .Select(pair => pair.Split('=', 2))
            .ToDictionary(pair => Decode(pair[0]), pair => Decode(pair[1]), StringComparer.Ordinal);

    private static string Decode(string value) => Uri.UnescapeDataString(value.Replace('+', ' '));
}
