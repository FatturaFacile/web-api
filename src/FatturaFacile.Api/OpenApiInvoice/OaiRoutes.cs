// <copyright file="OaiRoutes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Api.OpenApiInvoice;

/// <summary>The shared values of the OpenAPI.com Invoice routes.</summary>
public static class OaiRoutes
{
    /// <summary>The route prefix.</summary>
    public const string Root = "api/v{version:apiVersion}/openapi-invoice";

    /// <summary>The module code.</summary>
    public const string Module = "openapi_invoice";

    /// <summary>Gets the address under which a request reached the API.</summary>
    /// <param name="request">The request.</param>
    /// <returns>The base address.</returns>
    public static string RequestAddress(HttpRequest request)
    {
        ArgumentNullException.ThrowIfNull(request);
        return $"{request.Scheme}://{request.Host}{request.PathBase}";
    }

    /// <summary>Reads a request body as an object.</summary>
    /// <param name="element">The body.</param>
    /// <returns>The object, empty when the body is not one.</returns>
    public static System.Text.Json.Nodes.JsonObject Body(System.Text.Json.JsonElement element) =>
        element.ValueKind == System.Text.Json.JsonValueKind.Object ? System.Text.Json.Nodes.JsonObject.Create(element)! : [];
}
