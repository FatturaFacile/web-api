// <copyright file="I18nController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Asp.Versioning;
using FatturaFacile.Api.Hosting;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.LocalizationAdmin;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.ValueObjects;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace FatturaFacile.Api.Controllers;

/// <summary>Versioned dictionaries of the clients: public, with the texts of the company for its members.</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/i18n")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class I18nController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>Gets the merged dictionary of a locale, whole or as a delta.</summary>
    /// <param name="locale">it-CH, it-IT, de-CH, fr-CH, en (or en-US, it, de, fr).</param>
    /// <param name="sinceVersion">The version the client holds.</param>
    /// <param name="sinceTimestamp">Unix time or ISO 8601 date of the last synchronisation.</param>
    /// <param name="includeMetadata">Adds the details of customised and protected texts (administrators).</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The dictionary, or 304.</returns>
    [HttpGet("bundles/{locale}", Name = "api.v1.i18n.bundles.show")]
    [AllowAnonymous]
    [EnableRateLimiting(RateLimitingSettings.DictionaryPolicy)]
    [ProducesResponseType<ApiResponse<BundleDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status304NotModified)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public Task<IActionResult> Bundle(
        string locale,
        [FromQuery(Name = "since_version")] string? sinceVersion,
        [FromQuery(Name = "since_timestamp")] string? sinceTimestamp,
        [FromQuery(Name = "include_metadata")] string? includeMetadata,
        CancellationToken cancellationToken)
    {
        var metadata = string.Equals(includeMetadata, "1", StringComparison.Ordinal) || string.Equals(includeMetadata, "true", StringComparison.OrdinalIgnoreCase);
        return AnswerAsync(new GetBundleQuery(Resolve(locale), sinceVersion, sinceTimestamp, metadata), "i18n_customizer.bundle", "Bundle loaded.", cancellationToken);
    }

    /// <summary>Gets the whole dictionary of a locale.</summary>
    /// <param name="locale">The locale.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The dictionary, or 304.</returns>
    [HttpGet("dictionary", Name = "api.v1.i18n.dictionary")]
    [AllowAnonymous]
    [EnableRateLimiting(RateLimitingSettings.DictionaryPolicy)]
    [ProducesResponseType<ApiResponse<BundleDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status304NotModified)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public Task<IActionResult> Dictionary([FromQuery] string? locale, CancellationToken cancellationToken) =>
        AnswerAsync(new GetBundleQuery(Resolve(locale)), "i18n_customizer.dictionary", "Dictionary loaded.", cancellationToken);

    /// <summary>Gets how to receive live translation changes.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The channel.</returns>
    [HttpGet("realtime", Name = "api.v1.i18n.realtime")]
    [Authorize]
    [ProducesResponseType<ApiResponse<TranslationRealtimeDto>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Realtime(CancellationToken cancellationToken) =>
        Ok(ApiResponse.Success(await mediator.Send(new GetTranslationRealtimeQuery(), cancellationToken).ConfigureAwait(false)));

    private static LocaleCode Resolve(string? locale) =>
        CustomizerLocales.Find(locale)
            ?? (locale is { Length: 2 } ? LocaleCode.ResolveBestMatch(locale) : null)
            ?? throw EntityNotFoundException.For("Locale", locale ?? string.Empty);

    private async Task<IActionResult> AnswerAsync(GetBundleQuery query, string key, string fallback, CancellationToken cancellationToken)
    {
        var bundle = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        var cache = User.Identity?.IsAuthenticated == true ? "private, no-cache" : "public, max-age=300, stale-while-revalidate=60";
        Response.Headers.ETag = bundle.Etag;
        Response.Headers.Vary = "Authorization, X-Tenant-Id, Accept-Encoding";
        Response.Headers.CacheControl = query.IncludeMetadata ? "private, no-store" : cache;
        if (!query.IncludeMetadata && bundle.Matches(Request.Headers.IfNoneMatch.ToString()))
        {
            return StatusCode(StatusCodes.Status304NotModified);
        }

        var message = await messages.TranslateAsync(key, fallback, cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(bundle, message));
    }
}
