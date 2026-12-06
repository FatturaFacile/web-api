// <copyright file="ScimControllerBase.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Scim;

/// <summary>
/// The shared plumbing of the SCIM controllers: bodies in the "application/scim+json" media type and absolute resource
/// URLs.
/// </summary>
public abstract class ScimControllerBase : ControllerBase
{
    /// <summary>
    /// Gets the absolute URL of the SCIM root of this request.
    /// </summary>
    protected string BaseUrl => $"{Request.Scheme}://{Request.Host}{Request.PathBase}/api/v1/scim/v2";

    /// <summary>
    /// Builds a SCIM response.
    /// </summary>
    /// <param name="status">The HTTP status.</param>
    /// <param name="document">The document.</param>
    /// <returns>The result.</returns>
    protected static ContentResult Scim(int status, object document) => new()
    {
        StatusCode = status,
        ContentType = ScimWire.ContentType,
        Content = JsonSerializer.Serialize(document),
    };
}
