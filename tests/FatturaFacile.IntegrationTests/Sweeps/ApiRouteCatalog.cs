// <copyright file="ApiRouteCatalog.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Microsoft.AspNetCore.Routing;
using Microsoft.AspNetCore.Routing.Patterns;
using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.IntegrationTests.Sweeps;

/// <summary>Reads the routes of the running API from its endpoint table.</summary>
public static class ApiRouteCatalog
{
    private const string VersionParameter = "version";

    public static IReadOnlyList<ApiRoute> Read(IServiceProvider services)
    {
        ArgumentNullException.ThrowIfNull(services);
        var routes = new List<ApiRoute>();
        foreach (var endpoint in services.GetRequiredService<EndpointDataSource>().Endpoints.OfType<RouteEndpoint>())
        {
            var pattern = endpoint.RoutePattern.RawText;
            var methods = endpoint.Metadata.GetMetadata<HttpMethodMetadata>()?.HttpMethods;
            if (pattern is null || methods is null || !pattern.TrimStart('/').StartsWith("api/", StringComparison.Ordinal))
            {
                continue;
            }

            var path = "/" + string.Join('/', endpoint.RoutePattern.PathSegments.Select(Fill));
            var hasParameters = endpoint.RoutePattern.Parameters.Any(p => !string.Equals(p.Name, VersionParameter, StringComparison.Ordinal));
            routes.AddRange(methods.Select(method => new ApiRoute(method, pattern, path, hasParameters)));
        }

        return [.. routes.OrderBy(r => r.Pattern, StringComparer.Ordinal).ThenBy(r => r.Method, StringComparer.Ordinal)];
    }

    private static string Fill(RoutePatternPathSegment segment) => string.Concat(segment.Parts.Select(Fill));

    private static string Fill(RoutePatternPart part) => part switch
    {
        RoutePatternLiteralPart literal => literal.Content,
        RoutePatternSeparatorPart separator => separator.Content,
        RoutePatternParameterPart parameter => Value(parameter),
        _ => string.Empty,
    };

    private static string Value(RoutePatternParameterPart parameter)
    {
        var numeric = parameter.ParameterPolicies.Any(p => string.Equals(p.Content, "int", StringComparison.Ordinal) || string.Equals(p.Content, "long", StringComparison.Ordinal));
        return numeric || string.Equals(parameter.Name, VersionParameter, StringComparison.Ordinal)
            ? "1"
            : Guid.CreateVersion7().ToString();
    }
}
