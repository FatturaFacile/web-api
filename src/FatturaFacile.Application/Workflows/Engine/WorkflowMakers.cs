// <copyright file="WorkflowMakers.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using System.Text.Json.Nodes;

namespace FatturaFacile.Application.Workflows.Engine;

/// <summary>
/// The makers of a document (four-eyes): users kept in the context of an instance who never decide on it, besides the
/// initiator.
/// </summary>
public static class WorkflowMakers
{
    /// <summary>The context property.</summary>
    public const string Property = "maker_user_ids";

    /// <summary>Reads the makers of a context.</summary>
    /// <param name="contextJson">The context snapshot.</param>
    /// <returns>The makers.</returns>
    public static IReadOnlyList<Guid> Read(string contextJson)
    {
        ArgumentNullException.ThrowIfNull(contextJson);
        var root = WorkflowJson.Element(contextJson);
        List<Guid> makers = [];
        if (root.ValueKind != JsonValueKind.Object || !root.TryGetProperty(Property, out var list) || list.ValueKind != JsonValueKind.Array)
        {
            return makers;
        }

        for (var index = 0; index < list.GetArrayLength(); index++)
        {
            var value = list[index];
            if (value.ValueKind == JsonValueKind.String && Guid.TryParse(value.GetString(), out var maker))
            {
                makers.Add(maker);
            }
        }

        return makers;
    }

    /// <summary>Writes the makers into a context.</summary>
    /// <param name="context">The context.</param>
    /// <param name="makers">The makers.</param>
    public static void Write(JsonObject context, IEnumerable<Guid> makers)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(makers);
        context[Property] = new JsonArray([.. makers.Distinct().Select(m => (JsonNode)JsonValue.Create(m.ToString()))]);
    }
}
