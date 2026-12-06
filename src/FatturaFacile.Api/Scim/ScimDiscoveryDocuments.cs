// <copyright file="ScimDiscoveryDocuments.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Api.Scim;

/// <summary>
/// The static discovery documents of the SCIM service.
/// </summary>
public static class ScimDiscoveryDocuments
{
    /// <summary>
    /// Builds the service provider configuration.
    /// </summary>
    /// <param name="baseUrl">The absolute SCIM root.</param>
    /// <returns>The document.</returns>
    public static IReadOnlyDictionary<string, object?> ServiceProviderConfig(string baseUrl) => new Dictionary<string, object?>(StringComparer.Ordinal)
    {
        ["schemas"] = new[] { "urn:ietf:params:scim:schemas:core:2.0:ServiceProviderConfig" },
        ["patch"] = new Dictionary<string, object?>(StringComparer.Ordinal) { ["supported"] = true },
        ["bulk"] = new Dictionary<string, object?>(StringComparer.Ordinal) { ["supported"] = false, ["maxOperations"] = 0, ["maxPayloadSize"] = 0 },
        ["filter"] = new Dictionary<string, object?>(StringComparer.Ordinal) { ["supported"] = true, ["maxResults"] = 100 },
        ["changePassword"] = new Dictionary<string, object?>(StringComparer.Ordinal) { ["supported"] = false },
        ["sort"] = new Dictionary<string, object?>(StringComparer.Ordinal) { ["supported"] = false },
        ["etag"] = new Dictionary<string, object?>(StringComparer.Ordinal) { ["supported"] = false },
        ["authenticationSchemes"] = new[]
        {
            new Dictionary<string, object?>(StringComparer.Ordinal)
            {
                ["type"] = "oauthbearertoken",
                ["name"] = "Bearer token",
                ["description"] = "The SCIM token issued in the security settings of the tenant.",
                ["primary"] = true,
            },
        },
        ["meta"] = new Dictionary<string, object?>(StringComparer.Ordinal) { ["resourceType"] = "ServiceProviderConfig", ["location"] = baseUrl + "/ServiceProviderConfig" },
    };

    /// <summary>
    /// Builds the resource types.
    /// </summary>
    /// <param name="baseUrl">The absolute SCIM root.</param>
    /// <returns>The documents.</returns>
    public static IReadOnlyList<IReadOnlyDictionary<string, object?>> ResourceTypes(string baseUrl) =>
    [
        ResourceType("User", "/Users", ScimWire.UserSchema, baseUrl),
        ResourceType("Group", "/Groups", ScimWire.GroupSchema, baseUrl),
    ];

    /// <summary>
    /// Builds the schemas.
    /// </summary>
    /// <param name="baseUrl">The absolute SCIM root.</param>
    /// <returns>The documents.</returns>
    public static IReadOnlyList<IReadOnlyDictionary<string, object?>> Schemas(string baseUrl) =>
    [
        Schema(ScimWire.UserSchema, "User", ["userName", "displayName", "active", "emails"], baseUrl),
        Schema(ScimWire.GroupSchema, "Group", ["displayName", "members"], baseUrl),
    ];

    private static Dictionary<string, object?> ResourceType(string name, string endpoint, string schema, string baseUrl) => new(StringComparer.Ordinal)
    {
        ["schemas"] = new[] { "urn:ietf:params:scim:schemas:core:2.0:ResourceType" },
        ["id"] = name,
        ["name"] = name,
        ["endpoint"] = endpoint,
        ["schema"] = schema,
        ["meta"] = new Dictionary<string, object?>(StringComparer.Ordinal) { ["resourceType"] = "ResourceType", ["location"] = baseUrl + "/ResourceTypes/" + name },
    };

    private static Dictionary<string, object?> Schema(string id, string name, string[] attributes, string baseUrl) => new(StringComparer.Ordinal)
    {
        ["schemas"] = new[] { "urn:ietf:params:scim:schemas:core:2.0:Schema" },
        ["id"] = id,
        ["name"] = name,
        ["attributes"] = attributes.Select(a => new Dictionary<string, object?>(StringComparer.Ordinal) { ["name"] = a, ["mutability"] = "readWrite" }).ToArray(),
        ["meta"] = new Dictionary<string, object?>(StringComparer.Ordinal) { ["resourceType"] = "Schema", ["location"] = baseUrl + "/Schemas/" + id },
    };
}
