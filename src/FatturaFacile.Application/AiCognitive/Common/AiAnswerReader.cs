// <copyright file="AiAnswerReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;

namespace FatturaFacile.Application.AiCognitive.Common;

/// <summary>
/// Reads the JSON object a model answered with, tolerating a Markdown code fence around it (Laravel "AiCompletionResult::json").
/// </summary>
public static partial class AiAnswerReader
{
    [GeneratedRegex(@"```(?:json)?\s*(?<body>.*?)```", RegexOptions.IgnoreCase | RegexOptions.Singleline | RegexOptions.CultureInvariant | RegexOptions.ExplicitCapture, matchTimeoutMilliseconds: 1000)]
    private static partial Regex CodeFence { get; }

    /// <summary>Reads an answer as a JSON object.</summary>
    /// <param name="content">The answer.</param>
    /// <returns>The object, or <see langword="null"/> when the answer is not a JSON object.</returns>
    public static JsonObject? ReadObject(string? content)
    {
        var text = (content ?? string.Empty).Trim();
        var fenced = CodeFence.Match(text);
        if (fenced.Success)
        {
            text = fenced.Groups["body"].Value.Trim();
        }

        try
        {
            return JsonNode.Parse(text) as JsonObject;
        }
        catch (JsonException)
        {
            return null;
        }
    }
}
