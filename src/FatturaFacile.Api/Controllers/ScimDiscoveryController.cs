// <copyright file="ScimDiscoveryController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Asp.Versioning;
using FatturaFacile.Api.Scim;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The SCIM 2.0 discovery endpoints: service provider configuration, resource types and schemas.
/// </summary>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/scim/v2")]
[AllowAnonymous]
[ScimAuthenticate]
[ScimErrors]
public sealed class ScimDiscoveryController : ScimControllerBase
{
    /// <summary>
    /// Describes the supported features.
    /// </summary>
    /// <returns>The configuration.</returns>
    [HttpGet("ServiceProviderConfig", Name = "scim.service-provider-config")]
    public IActionResult ServiceProviderConfig() => Scim(StatusCodes.Status200OK, ScimDiscoveryDocuments.ServiceProviderConfig(BaseUrl));

    /// <summary>
    /// Lists the resource types.
    /// </summary>
    /// <returns>The resource types.</returns>
    [HttpGet("ResourceTypes", Name = "scim.resource-types")]
    public IActionResult ResourceTypes() => Scim(StatusCodes.Status200OK, ScimWire.List(ScimDiscoveryDocuments.ResourceTypes(BaseUrl), ScimDiscoveryDocuments.ResourceTypes(BaseUrl).Count, 1));

    /// <summary>
    /// Lists the schemas.
    /// </summary>
    /// <returns>The schemas.</returns>
    [HttpGet("Schemas", Name = "scim.schemas")]
    public IActionResult Schemas() => Scim(StatusCodes.Status200OK, ScimWire.List(ScimDiscoveryDocuments.Schemas(BaseUrl), ScimDiscoveryDocuments.Schemas(BaseUrl).Count, 1));

    /// <summary>
    /// Reads one schema.
    /// </summary>
    /// <param name="id">The schema URN.</param>
    /// <returns>The schema, or 404.</returns>
    [HttpGet("Schemas/{id}", Name = "scim.schemas.show")]
    public IActionResult Schema(string id)
    {
        var schema = ScimDiscoveryDocuments.Schemas(BaseUrl).FirstOrDefault(s => string.Equals((string?)s["id"], id, StringComparison.Ordinal));
        return schema is null
            ? Scim(StatusCodes.Status404NotFound, ScimWire.Error(StatusCodes.Status404NotFound, "The schema does not exist."))
            : Scim(StatusCodes.Status200OK, schema);
    }
}
