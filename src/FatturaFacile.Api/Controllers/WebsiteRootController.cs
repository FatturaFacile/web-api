// <copyright file="WebsiteRootController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Asp.Versioning;
using FatturaFacile.Api.Hosting;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace FatturaFacile.Api.Controllers;

/// <summary>Sends visitors of the API root to the public website.</summary>
/// <param name="settings">The website settings.</param>
[ApiController]
[ApiVersionNeutral]
[Route("")]
[ApiExplorerSettings(IgnoreApi = true)]
[AllowAnonymous]
public sealed class WebsiteRootController(IOptions<WebsiteSettings> settings) : ControllerBase
{
    /// <summary>Redirects permanently to the public website.</summary>
    /// <returns>A 301 response.</returns>
    [HttpGet("", Name = "website.root")]
    [ProducesResponseType(StatusCodes.Status301MovedPermanently)]
    public IActionResult Index() => RedirectPermanent(settings.Value.PublicUrl.AbsoluteUri);
}
