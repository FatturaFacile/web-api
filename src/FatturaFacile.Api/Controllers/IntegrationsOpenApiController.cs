// <copyright file="IntegrationsOpenApiController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Integrations;
using FatturaFacile.Api.Tenancy;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Net.Http.Headers;

namespace FatturaFacile.Api.Controllers;

/// <summary>The OpenAPI specification for the developer portal of the owners and admins.</summary>
/// <param name="specifications">The documents.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}")]
[RequireTenantContext]
public sealed class IntegrationsOpenApiController(OpenApiSpecProvider specifications) : ControllerBase
{
    /// <summary>The specification as JSON; supports If-None-Match.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The document, or 304.</returns>
    [HttpGet("openapi.json", Name = "integrations.openapi.json")]
    [ModuleAccess(IntegrationsRoutes.Module)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status304NotModified)]
    public Task<IActionResult> Json(CancellationToken cancellationToken) => ServeAsync(yaml: false, "application/json", cancellationToken);

    /// <summary>The specification as YAML; supports If-None-Match.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The YAML document, or 304.</returns>
    [HttpGet("openapi.yaml", Name = "integrations.openapi.yaml")]
    [ModuleAccess(IntegrationsRoutes.Module)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status304NotModified)]
    public Task<IActionResult> Yaml(CancellationToken cancellationToken) => ServeAsync(yaml: true, "application/yaml", cancellationToken);

    private async Task<IActionResult> ServeAsync(bool yaml, string contentType, CancellationToken cancellationToken)
    {
        var file = await specifications.GetAsync(yaml, cancellationToken).ConfigureAwait(false);
        Response.Headers.CacheControl = "private, max-age=300";
        return File(file.Content, contentType, lastModified: null, new EntityTagHeaderValue(file.ETag));
    }
}
