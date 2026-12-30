// <copyright file="OpenApiSchemaIds.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Reflection;
using System.Text.Json.Serialization.Metadata;
using FatturaFacile.Application;
using FatturaFacile.Domain.Common;
using Microsoft.AspNetCore.OpenApi;

namespace FatturaFacile.Api.Hosting;

/// <summary>
/// Builds OpenAPI schema reference ids that stay unique when two modules declare a type with the same name.
/// The default id is the bare type name, so such types would silently share a single schema.
/// </summary>
public static class OpenApiSchemaIds
{
    private const string RootNamespace = "FatturaFacile.";

    private static readonly HashSet<string> AmbiguousNames = FindAmbiguousNames(
        typeof(OpenApiSchemaIds).Assembly,
        typeof(ApplicationLayerRegistration).Assembly,
        typeof(Money).Assembly);

    /// <summary>
    /// Returns the default schema reference id, prefixed with the module of every ambiguous type it is made of.
    /// </summary>
    /// <param name="typeInfo">The serialization metadata of the type being described.</param>
    /// <returns>The reference id, or <see langword="null"/> when the schema must be inlined.</returns>
    public static string? Create(JsonTypeInfo typeInfo)
    {
        ArgumentNullException.ThrowIfNull(typeInfo);

        var id = OpenApiOptions.CreateDefaultSchemaReferenceId(typeInfo);
        return id is null ? null : string.Concat(Qualifiers(typeInfo.Type)) + id;
    }

    private static IEnumerable<string> Qualifiers(Type type) =>
        type switch
        {
            { IsArray: true } => Qualifiers(type.GetElementType()!),
            { IsGenericType: true } => type.GetGenericArguments().SelectMany(Qualifiers),
            _ => OwnQualifier(type),
        };

    private static IEnumerable<string> OwnQualifier(Type type) =>
        AmbiguousNames.Contains(type.Name) && type.FullName?.StartsWith(RootNamespace, StringComparison.Ordinal) == true
            ? [Qualifier(type)]
            : [];

    private static string Qualifier(Type type)
    {
        var segments = type.Namespace!.Split('.').Skip(2);
        return string.Concat(type.DeclaringType is { } outer ? segments.Append(outer.Name) : segments);
    }

    private static HashSet<string> FindAmbiguousNames(params Assembly[] assemblies) =>
        assemblies
            .SelectMany(assembly => assembly.GetTypes())
            .Where(type => type.IsVisible && !type.IsGenericType && type.FullName!.StartsWith(RootNamespace, StringComparison.Ordinal))
            .GroupBy(type => type.Name, StringComparer.Ordinal)
            .Where(group => group.Skip(1).Any())
            .Select(group => group.Key)
            .ToHashSet(StringComparer.Ordinal);
}
