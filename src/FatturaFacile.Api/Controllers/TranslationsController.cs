// <copyright file="TranslationsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Asp.Versioning;
using FatturaFacile.Application.Responses;
using FatturaFacile.Application.Translations;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// Backend-driven i18n: the translation bundles of the clients (Angular SPA, WPF).
/// </summary>
/// <param name="mediator">The mediator.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/translations")]
[Produces("application/json")]
[AllowAnonymous]
public sealed class TranslationsController(ISender mediator) : ControllerBase
{
    /// <summary>
    /// Gets the translations of a locale (with fallbacks), optionally limited to a group.
    /// </summary>
    /// <param name="locale">The locale (it-CH, de-CH, fr-CH, en, it-IT).</param>
    /// <param name="group">The optional group.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The bundle.</returns>
    [HttpGet("{locale}")]
    [ProducesResponseType<ApiResponse<TranslationBundleDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Get(string locale, [FromQuery] string? group, CancellationToken cancellationToken)
    {
        var bundle = await mediator.Send(new GetTranslationsQuery(locale, group), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(bundle));
    }
}
