// <copyright file="SettingsTranslationsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using Asp.Versioning;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Api.TransferPricing;
using FatturaFacile.Application.LocalizationAdmin;
using FatturaFacile.Application.Responses;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace FatturaFacile.Api.Controllers;

/// <summary>The translation editor of a company.</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/settings/translations")]
[Produces("application/json")]
[Authorize]
[RequireTenantContext]
public sealed class SettingsTranslationsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>Lists the dictionary of one locale.</summary>
    /// <param name="locale">The locale.</param>
    /// <param name="group">The group.</param>
    /// <param name="missing">Only the keys without a text ("1" or "true").</param>
    /// <param name="search">A searched text.</param>
    /// <param name="page">The page.</param>
    /// <param name="perPage">The page size.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The matching rows.</returns>
    [HttpGet(Name = "api.v1.localization.translations.index")]
    [ProducesResponseType<ApiResponse<TranslationPageDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> List(
        [FromQuery(Name = "filter[locale]")] string? locale,
        [FromQuery(Name = "filter[group]")] string? group,
        [FromQuery(Name = "filter[missing]")] string? missing,
        [FromQuery(Name = "filter[search]")] string? search,
        [FromQuery] int? page,
        [FromQuery(Name = "per_page")] int? perPage,
        CancellationToken cancellationToken)
    {
        var onlyMissing = string.Equals(missing, "1", StringComparison.Ordinal) || string.Equals(missing, "true", StringComparison.OrdinalIgnoreCase);
        var result = await mediator.Send(new ListTranslationsQuery(locale, group, onlyMissing, search, page ?? 1, perPage ?? 50), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("localization.translations", "Translations loaded.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Downloads the texts of some locales as a sheet.</summary>
    /// <param name="locales">The locales.</param>
    /// <param name="indexedLocales">The locales in the "locales[]" form.</param>
    /// <param name="format">"xlsx" or "csv".</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The file.</returns>
    [HttpGet("export", Name = "api.v1.localization.translations.export")]
    [ProducesResponseType<FileContentResult>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Export(
        [FromQuery] string[] locales,
        [FromQuery(Name = "locales[]")] string[] indexedLocales,
        [FromQuery] string? format,
        CancellationToken cancellationToken)
    {
        var file = await mediator.Send(new ExportTranslationsQuery([.. locales ?? [], .. indexedLocales ?? []], format), cancellationToken).ConfigureAwait(false);
        return File(file.Content.ToArray(), file.ContentType, file.FileName);
    }

    /// <summary>Imports a sheet as overrides of the company.</summary>
    /// <param name="file">The sheet.</param>
    /// <param name="dryRun">Preview only ("1" or "true").</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The outcome.</returns>
    [HttpPost("import", Name = "api.v1.localization.translations.import")]
    [EnableRateLimiting(Hosting.RateLimitingSettings.SensitiveSystemPolicy)]
    [Consumes("multipart/form-data")]
    [ProducesResponseType<ApiResponse<TranslationImportDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> Import(IFormFile? file, [FromForm(Name = "dry_run")] string? dryRun, CancellationToken cancellationToken)
    {
        var content = ReadOnlyMemory<byte>.Empty;
        if (file is not null)
        {
            // One byte more than the limit is enough for the validator to refuse the file.
            var buffer = new byte[(int)Math.Min(file.Length, ImportTranslationsCommandValidator.MaxBytes + 1L)];
            var stream = file.OpenReadStream();
            await using (stream.ConfigureAwait(false))
            {
                await stream.ReadExactlyAsync(buffer, cancellationToken).ConfigureAwait(false);
            }

            content = buffer;
        }

        var preview = string.Equals(dryRun, "1", StringComparison.Ordinal) || string.Equals(dryRun, "true", StringComparison.OrdinalIgnoreCase);
        var result = await mediator.Send(new ImportTranslationsCommand(file?.FileName, content, preview), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("localization.imported", "Translation sheet processed.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Creates or changes the override of one text.</summary>
    /// <param name="group">The group.</param>
    /// <param name="key">The key.</param>
    /// <param name="body">The body.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The text.</returns>
    [HttpPut("{group}/{key}", Name = "api.v1.localization.translations.update")]
    [ProducesResponseType<ApiResponse<TranslationRowDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> Upsert(string group, string key, TranslationValueBody body, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new UpsertTranslationCommand(group + "." + key, body?.Locale, body?.Value), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("localization.translation_saved", "Translation saved.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }
}
