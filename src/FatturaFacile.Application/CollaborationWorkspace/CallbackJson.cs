// <copyright file="CallbackJson.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;

namespace FatturaFacile.Application.CollaborationWorkspace;

/// <summary>Reads the loosely shaped bodies of the platforms.</summary>
internal static class CallbackJson
{
    /// <summary>Walks a path of properties; a number walks an array.</summary>
    /// <param name="element">The element.</param>
    /// <param name="path">The path.</param>
    /// <returns>The element found, or an undefined one.</returns>
    public static JsonElement At(JsonElement element, params string[] path)
    {
        foreach (var name in path)
        {
            if (element.ValueKind == JsonValueKind.Object && element.TryGetProperty(name, out var child))
            {
                element = child;
            }
            else if (element.ValueKind == JsonValueKind.Array && int.TryParse(name, System.Globalization.CultureInfo.InvariantCulture, out var index) && index < element.GetArrayLength())
            {
                element = element[index];
            }
            else
            {
                return default;
            }
        }

        return element;
    }

    /// <summary>Reads a text at a path.</summary>
    /// <param name="element">The element.</param>
    /// <param name="path">The path.</param>
    /// <returns>The text; empty when there is none.</returns>
    public static string Text(JsonElement element, params string[] path)
    {
        var found = At(element, path);
        return found.ValueKind == JsonValueKind.String ? found.GetString()! : string.Empty;
    }
}
