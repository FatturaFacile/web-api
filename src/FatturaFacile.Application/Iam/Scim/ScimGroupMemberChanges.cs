// <copyright file="ScimGroupMemberChanges.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace FatturaFacile.Application.Iam.Scim;

/// <summary>
/// The membership changes of a SCIM group PATCH.
/// </summary>
/// <param name="Add">The users joining the group.</param>
/// <param name="Remove">The users leaving the group.</param>
/// <param name="Replace">The complete membership when a replace operation was sent, otherwise <see langword="null"/>.</param>
public sealed partial record ScimGroupMemberChanges(IReadOnlyList<Guid> Add, IReadOnlyList<Guid> Remove, IReadOnlyList<Guid>? Replace)
{
    [GeneratedRegex("value\\s+eq\\s+\"(?<id>[^\"]+)\"", RegexOptions.IgnoreCase, matchTimeoutMilliseconds: 250)]
    private static partial Regex FilteredId { get; }

    /// <summary>
    /// Reads the member operations; attributes other than "members" (such as the display name) are ignored.
    /// </summary>
    /// <param name="operations">The PATCH operations.</param>
    /// <returns>The changes.</returns>
    public static ScimGroupMemberChanges From(IEnumerable<ScimPatchOperation> operations)
    {
        ArgumentNullException.ThrowIfNull(operations);
        List<Guid> add = [];
        List<Guid> remove = [];
        List<Guid>? replace = null;
        foreach (var operation in operations)
        {
            var path = operation.Path ?? string.Empty;
            if (!path.StartsWith("members", StringComparison.OrdinalIgnoreCase))
            {
                continue;
            }

            var ids = Ids(operation.Value);
            var filtered = FilteredId.Match(path);
            if (filtered.Success && Guid.TryParse(filtered.Groups["id"].Value, CultureInfo.InvariantCulture, out var one))
            {
                ids.Add(one);
            }

            var op = operation.Op ?? string.Empty;
            if (string.Equals(op, "add", StringComparison.OrdinalIgnoreCase))
            {
                add.AddRange(ids);
            }
            else if (string.Equals(op, "remove", StringComparison.OrdinalIgnoreCase))
            {
                remove.AddRange(ids);
            }
            else if (string.Equals(op, "replace", StringComparison.OrdinalIgnoreCase))
            {
                replace = ids;
            }
        }

        return new ScimGroupMemberChanges(add, remove, replace);
    }

    private static List<Guid> Ids(JsonElement? value)
    {
        List<Guid> ids = [];
        if (value is not { } element)
        {
            return ids;
        }

        if (element.ValueKind == JsonValueKind.Array)
        {
            for (var i = 0; i < element.GetArrayLength(); i++)
            {
                AddId(ids, element[i]);
            }
        }
        else
        {
            AddId(ids, element);
        }

        return ids;
    }

    private static void AddId(List<Guid> ids, JsonElement item)
    {
        if (Guid.TryParse(MemberText(item), CultureInfo.InvariantCulture, out var id))
        {
            ids.Add(id);
        }
    }

    private static string? MemberText(JsonElement item) =>
        item.ValueKind == JsonValueKind.String ? item.GetString() : ObjectMemberText(item);

    private static string? ObjectMemberText(JsonElement item) =>
        item.ValueKind == JsonValueKind.Object && item.TryGetProperty("value", out var inner) && inner.ValueKind == JsonValueKind.String
            ? inner.GetString()
            : null;
}
