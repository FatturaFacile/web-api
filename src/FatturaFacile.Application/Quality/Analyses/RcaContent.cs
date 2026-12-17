// <copyright file="RcaContent.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using System.Text.Json.Nodes;
using FatturaFacile.Domain.Quality;

namespace FatturaFacile.Application.Quality.Analyses;

/// <summary>Keeps only the documented keys of a validated content document.</summary>
public static class RcaContent
{
    /// <summary>Normalises the content of a method.</summary>
    /// <param name="method">The analysis method.</param>
    /// <param name="content">The validated content.</param>
    /// <returns>The content as JSON.</returns>
    public static string Normalise(string method, JsonElement? content)
    {
        ArgumentNullException.ThrowIfNull(method);
        var document = method switch
        {
            QualityVocabulary.FiveWhys => new JsonObject
            {
                ["whys"] = List(Member(content, "whys"), why => new JsonObject { ["question"] = Copy(why, "question"), ["answer"] = Copy(why, "answer") }),
            },
            QualityVocabulary.Ishikawa => new JsonObject { ["categories"] = Categories(Member(content, "categories")) },
            QualityVocabulary.EightD => EightD(content),
            _ => [],
        };
        return document.ToJsonString();
    }

    private static JsonElement? Member(JsonElement? parent, string name) =>
        parent is { ValueKind: JsonValueKind.Object } value && value.TryGetProperty(name, out var found) && found.ValueKind != JsonValueKind.Null
            ? found
            : null;

    private static JsonNode? Copy(JsonElement? parent, string name) =>
        Member(parent, name) is { } found ? JsonNode.Parse(found.GetRawText()) : null;

    private static JsonArray List(JsonElement? value, Func<JsonElement, JsonNode?> item) =>
        value is { ValueKind: JsonValueKind.Array } list
            ? [.. Enumerable.Range(0, list.GetArrayLength()).Select(index => item(list[index]))]
            : [];

    private static JsonArray Values(JsonElement? parent, string name) =>
        List(Member(parent, name), v => JsonNode.Parse(v.GetRawText()));

    private static JsonObject Keys(JsonElement? source, params string[] names)
    {
        var result = new JsonObject();
        foreach (var name in names)
        {
            result[name] = Copy(source, name);
        }

        return result;
    }

    private static JsonObject Categories(JsonElement? sent)
    {
        var result = new JsonObject();
        foreach (var category in QualityVocabulary.IshikawaCategories)
        {
            result[category] = List(Member(sent, category), cause => new JsonObject
            {
                ["text"] = Copy(cause, "text"),
                ["sub_causes"] = Values(cause, "sub_causes"),
            });
        }

        return result;
    }

    private static JsonObject EightD(JsonElement? content)
    {
        var team = Member(content, "d1");
        var first = Keys(team, "leader", "sponsor");
        first["members"] = List(Member(team, "members"), m => Keys(m, "name", "role"));

        var description = new JsonObject();
        foreach (var key in QualityVocabulary.FiveWTwoH.Where(k => Member(Member(content, "d2"), k) is not null))
        {
            description[key] = Copy(Member(content, "d2"), key);
        }

        var cause = Keys(Member(content, "d4"), "root_cause", "escape_point");
        cause["analysis_ids"] = Values(Member(content, "d4"), "analysis_ids");
        var closure = Keys(Member(content, "d8"), "recognition", "signed_off_by");
        closure["closed"] = Member(Member(content, "d8"), "closed") is { ValueKind: JsonValueKind.True };

        return new JsonObject
        {
            ["d1"] = first,
            ["d2"] = description,
            ["d3"] = new JsonObject { ["actions"] = List(Member(Member(content, "d3"), "actions"), a => Keys(a, "description", "owner", "verified")) },
            ["d4"] = cause,
            ["d5"] = new JsonObject { ["selected_actions"] = Values(Member(content, "d5"), "selected_actions") },
            ["d6"] = Keys(Member(content, "d6"), "implementation", "validation"),
            ["d7"] = new JsonObject { ["measures"] = List(Member(Member(content, "d7"), "measures"), m => Keys(m, "type", "description")) },
            ["d8"] = closure,
        };
    }
}
