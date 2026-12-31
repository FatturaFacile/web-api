// <copyright file="ScimWire.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Iam.Scim;

namespace FatturaFacile.Api.Scim;

/// <summary>
/// The SCIM 2.0 wire format (RFC 7643 and RFC 7644): resource documents out, request documents in.
/// </summary>
public static class ScimWire
{
    /// <summary>
    /// The SCIM media type.
    /// </summary>
    public const string ContentType = "application/scim+json";

    /// <summary>
    /// The schema URN of a user.
    /// </summary>
    public const string UserSchema = "urn:ietf:params:scim:schemas:core:2.0:User";

    /// <summary>
    /// The schema URN of a group.
    /// </summary>
    public const string GroupSchema = "urn:ietf:params:scim:schemas:core:2.0:Group";

    /// <summary>
    /// The schema URN of a list response.
    /// </summary>
    public const string ListSchema = "urn:ietf:params:scim:api:messages:2.0:ListResponse";

    /// <summary>
    /// The schema URN of an error.
    /// </summary>
    public const string ErrorSchema = "urn:ietf:params:scim:api:messages:2.0:Error";

    /// <summary>
    /// Builds the document of a user.
    /// </summary>
    /// <param name="resource">The user.</param>
    /// <param name="location">The resource URL.</param>
    /// <returns>The document.</returns>
    public static IReadOnlyDictionary<string, object?> User(ScimUserResource resource, string location)
    {
        ArgumentNullException.ThrowIfNull(resource);
        return new Dictionary<string, object?>(StringComparer.Ordinal)
        {
            ["schemas"] = new[] { UserSchema },
            ["id"] = resource.Id.ToString("D"),
            ["userName"] = resource.UserName,
            ["displayName"] = resource.DisplayName,
            ["active"] = resource.Active,
            ["emails"] = new[] { new Dictionary<string, object?>(StringComparer.Ordinal) { ["value"] = resource.Email, ["type"] = "work", ["primary"] = true } },
            ["meta"] = Meta("User", resource.CreatedAt, location),
        };
    }

    /// <summary>
    /// Builds the document of a group.
    /// </summary>
    /// <param name="resource">The group.</param>
    /// <param name="location">The resource URL.</param>
    /// <param name="usersUrl">The URL of the users collection, to link the members.</param>
    /// <returns>The document.</returns>
    public static IReadOnlyDictionary<string, object?> Group(ScimGroupResource resource, string location, string usersUrl)
    {
        ArgumentNullException.ThrowIfNull(resource);
        return new Dictionary<string, object?>(StringComparer.Ordinal)
        {
            ["schemas"] = new[] { GroupSchema },
            ["id"] = resource.Id.ToString("D"),
            ["displayName"] = resource.DisplayName,
            ["members"] = resource.Members.Select(m => new Dictionary<string, object?>(StringComparer.Ordinal)
            {
                ["value"] = m.Id.ToString("D"),
                ["display"] = m.DisplayName,
                ["$ref"] = usersUrl + "/" + m.Id.ToString("D"),
            }).ToArray(),
            ["meta"] = Meta("Group", created: null, location),
        };
    }

    /// <summary>
    /// Builds a list response.
    /// </summary>
    /// <param name="resources">The resource documents of the page.</param>
    /// <param name="total">The total number of matches.</param>
    /// <param name="startIndex">The 1-based index of the first resource.</param>
    /// <returns>The document.</returns>
    public static IReadOnlyDictionary<string, object?> List(IReadOnlyList<IReadOnlyDictionary<string, object?>> resources, int total, int startIndex)
    {
        ArgumentNullException.ThrowIfNull(resources);
        return new Dictionary<string, object?>(StringComparer.Ordinal)
        {
            ["schemas"] = new[] { ListSchema },
            ["totalResults"] = total,
            ["startIndex"] = startIndex,
            ["itemsPerPage"] = resources.Count,
            ["Resources"] = resources,
        };
    }

    /// <summary>
    /// Builds an error document.
    /// </summary>
    /// <param name="status">The HTTP status.</param>
    /// <param name="detail">The explanation.</param>
    /// <param name="scimType">The SCIM error keyword, if any.</param>
    /// <returns>The document.</returns>
    public static IReadOnlyDictionary<string, object?> Error(int status, string detail, string? scimType = null)
    {
        var document = new Dictionary<string, object?>(StringComparer.Ordinal)
        {
            ["schemas"] = new[] { ErrorSchema },
            ["status"] = status.ToString(CultureInfo.InvariantCulture),
            ["detail"] = detail,
        };
        if (scimType is not null)
        {
            document["scimType"] = scimType;
        }

        return document;
    }

    /// <summary>
    /// Reads the attributes of a user document.
    /// </summary>
    /// <param name="body">The request body.</param>
    /// <returns>The attributes.</returns>
    public static ScimUserDraft ReadUser(JsonElement body)
    {
        EnsureObject(body);
        var userName = Text(body, "userName");
        var email = ReadEmail(body) ?? userName;
        var display = Text(body, "displayName") ?? FormattedName(body);
        var active = !body.TryGetProperty("active", out var flag) || IsActive(flag);
        return new ScimUserDraft(userName, email, display, active);
    }

    /// <summary>
    /// Reads the "Operations" of a PATCH request.
    /// </summary>
    /// <param name="body">The request body.</param>
    /// <returns>The operations.</returns>
    public static IReadOnlyList<ScimPatchOperation> ReadOperations(JsonElement body)
    {
        EnsureObject(body);
        return !body.TryGetProperty("Operations", out var operations) || operations.ValueKind != JsonValueKind.Array
            ? []
            : [.. EnumerateItems(operations).Select(ToOperation)];
    }

    /// <summary>
    /// Reads the member identifiers of a group document; values that are not UUIDs are skipped.
    /// </summary>
    /// <param name="body">The request body.</param>
    /// <returns>The identifiers.</returns>
    public static IReadOnlyList<Guid> ReadMembers(JsonElement body)
    {
        EnsureObject(body);
        if (!body.TryGetProperty("members", out var members) || members.ValueKind != JsonValueKind.Array)
        {
            return [];
        }

        List<Guid> ids = [];
        foreach (var member in EnumerateItems(members))
        {
            if (Guid.TryParse(Text(member, "value"), CultureInfo.InvariantCulture, out var id))
            {
                ids.Add(id);
            }
        }

        return ids;
    }

    /// <summary>
    /// Reads a string property of a JSON object.
    /// </summary>
    /// <param name="element">The object.</param>
    /// <param name="name">The property name.</param>
    /// <returns>The trimmed value, or <see langword="null"/>.</returns>
    public static string? Text(JsonElement element, string name) =>
        element.ValueKind == JsonValueKind.Object && element.TryGetProperty(name, out var value) && value.ValueKind == JsonValueKind.String
            ? value.GetString()?.Trim()
            : null;

    private static void EnsureObject(JsonElement body)
    {
        if (body.ValueKind != JsonValueKind.Object)
        {
            throw new BadRequestException("The request body must be a JSON object.");
        }
    }

    private static bool IsActive(JsonElement flag) =>
        flag.ValueKind != JsonValueKind.False
        && !(flag.ValueKind == JsonValueKind.String && string.Equals(flag.GetString(), "false", StringComparison.OrdinalIgnoreCase));

    private static ScimPatchOperation ToOperation(JsonElement operation) =>
        new(
            Text(operation, "op"),
            Text(operation, "path"),
            operation.ValueKind == JsonValueKind.Object && operation.TryGetProperty("value", out var value) ? value.Clone() : null);

    private static List<JsonElement> EnumerateItems(JsonElement array) =>
        [.. Enumerable.Range(0, array.GetArrayLength()).Select(i => array[i])];

    private static Dictionary<string, object?> Meta(string resourceType, DateTime? created, string location)
    {
        var meta = new Dictionary<string, object?>(StringComparer.Ordinal) { ["resourceType"] = resourceType, ["location"] = location };
        if (created is { } at)
        {
            meta["created"] = at.ToUniversalTime().ToString("O", CultureInfo.InvariantCulture);
        }

        return meta;
    }

    private static string? ReadEmail(JsonElement body)
    {
        if (!body.TryGetProperty("emails", out var emails) || emails.ValueKind != JsonValueKind.Array)
        {
            return null;
        }

        var items = EnumerateItems(emails).ToList();
        var primary = items.FirstOrDefault(e => e.ValueKind == JsonValueKind.Object && e.TryGetProperty("primary", out var p) && p.ValueKind == JsonValueKind.True);
        return Text(primary.ValueKind == JsonValueKind.Object ? primary : items.FirstOrDefault(), "value");
    }

    private static string? FormattedName(JsonElement body)
    {
        if (!body.TryGetProperty("name", out var name) || name.ValueKind != JsonValueKind.Object)
        {
            return null;
        }

        var formatted = Text(name, "formatted");
        if (!string.IsNullOrWhiteSpace(formatted))
        {
            return formatted;
        }

        var joined = string.Join(' ', new[] { Text(name, "givenName"), Text(name, "familyName") }.Where(p => !string.IsNullOrWhiteSpace(p)));
        return joined.Length == 0 ? null : joined;
    }
}
