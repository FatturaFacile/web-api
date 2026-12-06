// <copyright file="ScimUserPatcher.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using System.Text.Json;

namespace FatturaFacile.Application.Iam.Scim;

/// <summary>
/// Applies SCIM PATCH operations to the attributes of a user. Unknown attributes are ignored, as providers send
/// many that the application does not store.
/// </summary>
public static class ScimUserPatcher
{
    /// <summary>
    /// Applies the operations.
    /// </summary>
    /// <param name="current">The current attributes.</param>
    /// <param name="operations">The operations, in order.</param>
    /// <returns>The patched attributes.</returns>
    public static ScimUserDraft Apply(ScimUserDraft current, IEnumerable<ScimPatchOperation> operations)
    {
        ArgumentNullException.ThrowIfNull(current);
        ArgumentNullException.ThrowIfNull(operations);
        var draft = current;
        foreach (var operation in operations)
        {
            if (operation.Value is not { } value || string.Equals(operation.Op, "remove", StringComparison.OrdinalIgnoreCase))
            {
                continue;
            }

            draft = string.IsNullOrWhiteSpace(operation.Path)
                ? ApplyObject(draft, value)
                : ApplyAttribute(draft, operation.Path, value);
        }

        return draft;
    }

    [SuppressMessage("IDisposableAnalyzers.Correctness", "IDISP004:Don't ignore created IDisposable", Justification = "The object enumerator is a struct whose Dispose is a no-op; foreach disposes it.")]
    private static ScimUserDraft ApplyObject(ScimUserDraft draft, JsonElement value)
    {
        if (value.ValueKind != JsonValueKind.Object)
        {
            return draft;
        }

        var result = draft;
        foreach (var property in value.EnumerateObject())
        {
            result = ApplyAttribute(result, property.Name, property.Value);
        }

        return result;
    }

    private static ScimUserDraft ApplyAttribute(ScimUserDraft draft, string path, JsonElement value)
    {
        var key = path.StartsWith("emails", StringComparison.OrdinalIgnoreCase) ? "EMAILS" : path.ToUpperInvariant();
        return key switch
        {
            "ACTIVE" => draft with { Active = ReadBoolean(value, draft.Active) },
            "USERNAME" => draft with { UserName = ReadText(value) ?? draft.UserName },
            "DISPLAYNAME" => draft with { DisplayName = ReadText(value) ?? draft.DisplayName },
            "EMAILS" => draft with { Email = ReadEmail(value) ?? draft.Email },
            _ => draft,
        };
    }

    [SuppressMessage("Style", "IDE0072:Add missing cases", Justification = "Only booleans and boolean strings are meaningful; every other JSON kind keeps the fallback.")]
    private static bool ReadBoolean(JsonElement value, bool fallback) => value.ValueKind switch
    {
        JsonValueKind.True => true,
        JsonValueKind.False => false,
        JsonValueKind.String when bool.TryParse(value.GetString(), out var parsed) => parsed,
        _ => fallback,
    };

    private static string? ReadText(JsonElement value) => value.ValueKind == JsonValueKind.String ? value.GetString() : null;

    private static string? ReadEmail(JsonElement value)
    {
        if (value.ValueKind == JsonValueKind.Array)
        {
            return FirstEmail(value);
        }

        var isObject = value.ValueKind == JsonValueKind.Object;
        return isObject ? ReadMemberValue(value) : ReadText(value);
    }

    [SuppressMessage("IDisposableAnalyzers.Correctness", "IDISP004:Don't ignore created IDisposable", Justification = "The array enumerator is a struct whose Dispose is a no-op; it is enumerated to completion.")]
    private static string? FirstEmail(JsonElement value) => value.EnumerateArray().Select(ReadEmail).FirstOrDefault(e => e is not null);

    private static string? ReadMemberValue(JsonElement value) => value.TryGetProperty("value", out var inner) ? ReadText(inner) : null;
}
