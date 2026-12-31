// <copyright file="ApiDocumentationController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Asp.Versioning;
using FatturaFacile.Api.Documentation;
using FatturaFacile.Api.Hosting;
using FatturaFacile.Api.Integrations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Microsoft.Net.Http.Headers;

namespace FatturaFacile.Api.Controllers;

/// <summary>The API reference and the OpenAPI document for platform administrators and listed developers.</summary>
/// <param name="page">The HTML reference.</param>
/// <param name="specifications">The OpenAPI documents.</param>
/// <param name="settings">The documentation settings.</param>
[ApiController]
[ApiVersionNeutral]
[Route("")]
[ApiExplorerSettings(IgnoreApi = true)]
[Authorize(Policy = AuthorizationPolicies.ApiDocumentation)]
public sealed class ApiDocumentationController(ApiDocumentationPage page, OpenApiSpecProvider specifications, IOptions<ApiDocumentationSettings> settings)
    : ControllerBase
{
    /// <summary>The HTML reference of every operation.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The page, or 404 when the documentation is disabled.</returns>
    [HttpGet("api/documentation", Name = "documentation.ui")]
    [HttpGet("docs/api", Name = "documentation.reference")]
    public async Task<IActionResult> Reference(CancellationToken cancellationToken)
    {
        if (!settings.Value.Enabled)
        {
            return NotFound();
        }

        Response.Headers.CacheControl = "private, max-age=300";
        return Content(await page.GetAsync(cancellationToken).ConfigureAwait(false), "text/html; charset=utf-8");
    }

    /// <summary>The OpenAPI document as JSON; supports If-None-Match.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The document, 304, or 404 when the documentation is disabled.</returns>
    [HttpGet("docs", Name = "documentation.document")]
    [HttpGet("docs/api-docs.json", Name = "documentation.document.json")]
    [HttpGet("docs/api.json", Name = "documentation.reference.document")]
    public Task<IActionResult> Document(CancellationToken cancellationToken) =>
        ServeAsync(yaml: false, "application/json", cancellationToken);

    /// <summary>The OpenAPI document as YAML; supports If-None-Match.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The document, 304, or 404 when the documentation is disabled.</returns>
    [HttpGet("docs/api-docs.yaml", Name = "documentation.document.yaml")]
    public Task<IActionResult> Yaml(CancellationToken cancellationToken) =>
        ServeAsync(yaml: true, "application/yaml", cancellationToken);

    private async Task<IActionResult> ServeAsync(bool yaml, string contentType, CancellationToken cancellationToken)
    {
        if (!settings.Value.Enabled)
        {
            return NotFound();
        }

        var file = await specifications.GetAsync(yaml, cancellationToken).ConfigureAwait(false);
        Response.Headers.CacheControl = "private, max-age=300";
        return File(file.Content, contentType, lastModified: null, new EntityTagHeaderValue(file.ETag));
    }
}
