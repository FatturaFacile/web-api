// <copyright file="ApiContractJson.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Reflection;
using System.Text.Json;
using System.Text.Json.Serialization.Metadata;
using Microsoft.AspNetCore.Http.Json;

namespace FatturaFacile.Api.Hosting;

/// <summary>
/// The JSON options the OpenAPI document is generated from. They follow the snake_case names of the controllers; the
/// framework types (Identity endpoints, bearer tokens, problem details) keep the camelCase names they are served with.
/// </summary>
public static class ApiContractJson
{
    private const string FrameworkNamespace = "Microsoft.AspNetCore.";

    /// <summary>
    /// Applies the names of the controllers to the options.
    /// </summary>
    /// <param name="options">The options.</param>
    public static void Configure(JsonOptions options)
    {
        ArgumentNullException.ThrowIfNull(options);
        var json = options.SerializerOptions;
        json.PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower;
        json.TypeInfoResolver = (json.TypeInfoResolver ?? new DefaultJsonTypeInfoResolver()).WithAddedModifier(KeepFrameworkNames);
    }

    private static void KeepFrameworkNames(JsonTypeInfo type)
    {
        if (type.Kind != JsonTypeInfoKind.Object || type.Type.Namespace?.StartsWith(FrameworkNamespace, StringComparison.Ordinal) != true)
        {
            return;
        }

        foreach (var property in type.Properties)
        {
            // An explicit name ("[JsonPropertyName]") differs from the converted one and is left alone.
            if (property.AttributeProvider is MemberInfo member
                && string.Equals(property.Name, JsonNamingPolicy.SnakeCaseLower.ConvertName(member.Name), StringComparison.Ordinal))
            {
                property.Name = JsonNamingPolicy.CamelCase.ConvertName(member.Name);
            }
        }
    }
}
