// <copyright file="PayloadSamples.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Primitives;

namespace FatturaFacile.IntegrationTests.Sweeps;

/// <summary>Bodies, query strings and forms that give every known field a right, a wrong, an empty or no value.</summary>
public static class PayloadSamples
{
    private const string Id = "3f2a9c1e-5b7d-4e8a-9c3b-2d1f0a6e4b57";

    private static readonly object?[] Scalars =
        ["x", string.Empty, "1", "1.5", "-1", "2026-01-15", "2026-01-15T10:00:00Z", Id, "true", "false", 1, 0, -2.5m, true, false, null];

    private static readonly string[] Texts = ["x", string.Empty, " ", "1", "0", "-1", "1.5", "2026-01-15", "2026-01", Id, "true", "false", "a,b"];

    public static IReadOnlyList<JsonElement> Bodies(IReadOnlyList<string> names)
    {
        var row = Uniform(names, "1");
        var typedRow = Uniform(names, Id);
        List<object?> bodies =
        [
            .. Scalars.Select(value => Uniform(names, value)),
            Uniform(names, row),
            Uniform(names, new object?[] { typedRow, row, "x", 1, null }),
            Uniform(names, new[] { Id, Id }),
            Uniform(names, new object?[] { "x", 1, true, null }),
            Uniform(names, Array.Empty<object>()),
            new Dictionary<string, object?>(StringComparer.Ordinal),
            Array.Empty<object>(),
            "x",
        ];
        return [.. bodies.Select(body => JsonSerializer.SerializeToElement(body))];
    }

    public static IReadOnlyList<IQueryCollection> Queries(IReadOnlyList<string> names) =>
    [
        .. Fields(names).Select(fields => new QueryCollection(fields)),
        QueryCollection.Empty,
    ];

    public static IReadOnlyList<IFormCollection> Forms(IReadOnlyList<string> names) =>
    [
        .. Fields(names).Select(fields => new FormCollection(fields)),
        FormCollection.Empty,
    ];

    private static Dictionary<string, object?> Uniform(IReadOnlyList<string> names, object? value) =>
        names.ToDictionary(name => name, _ => value, StringComparer.Ordinal);

    private static IEnumerable<Dictionary<string, StringValues>> Fields(IReadOnlyList<string> names)
    {
        // Query strings and forms ignore the case of a key: "q" and "Q" are one field.
        var keys = names.Distinct(StringComparer.OrdinalIgnoreCase).ToList();
        var values = Texts.Select(text => new StringValues(text)).Append(new StringValues([Id, "x"]));
        return values.Select(value => keys.ToDictionary(name => name, _ => value, StringComparer.OrdinalIgnoreCase));
    }
}
