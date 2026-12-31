// <copyright file="I18nAdminController.cs" company="Fattura Facile">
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
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.RateLimiting;

namespace FatturaFacile.Api.Controllers;

/// <summary>Terminology management of a company (owners, administrators, ERP consultants).</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/i18n")]
[Produces("application/json")]
[Authorize]
[RequireTenantContext]
public sealed class I18nAdminController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Preset = "admin/presets/{presetCode:regex(^[[A-Za-z0-9_\\-]]{{1,60}}$)}";

    /// <summary>Explores the dictionary with the locales side by side.</summary>
    /// <param name="request">The filters and the page.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A page of keys.</returns>
    [HttpGet("admin/entries", Name = "api.v1.i18n.admin.entries")]
    [ProducesResponseType<ApiResponse<DictionaryEntryPageDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> Entries([FromQuery] DictionaryEntriesRequest request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return EntriesAsync(request, cancellationToken);
    }

    /// <summary>Saves company texts.</summary>
    /// <param name="command">The body.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The outcome.</returns>
    [HttpPut("admin/overrides", Name = "api.v1.i18n.admin.overrides.upsert")]
    [ProducesResponseType<ApiResponse<OverrideSaveDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> Upsert(UpsertOverridesCommand command, CancellationToken cancellationToken) =>
        await AnswerAsync(await mediator.Send(command, cancellationToken).ConfigureAwait(false), "i18n_customizer.saved", "Texts saved.", cancellationToken).ConfigureAwait(false);

    /// <summary>Resets company texts to the system texts.</summary>
    /// <param name="command">The body.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The outcome.</returns>
    [HttpDelete("admin/overrides", Name = "api.v1.i18n.admin.overrides.destroy")]
    [ProducesResponseType<ApiResponse<OverrideResetDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> Reset(ResetOverridesCommand command, CancellationToken cancellationToken) =>
        await AnswerAsync(await mediator.Send(command, cancellationToken).ConfigureAwait(false), "i18n_customizer.reset", "Texts reset.", cancellationToken).ConfigureAwait(false);

    /// <summary>Lists the terminology presets.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The presets.</returns>
    [HttpGet("admin/presets", Name = "api.v1.i18n.admin.presets.index")]
    [ProducesResponseType<ApiResponse<IReadOnlyList<PresetDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Presets(CancellationToken cancellationToken) =>
        await AnswerAsync(await mediator.Send(new ListPresetsQuery(), cancellationToken).ConfigureAwait(false), "i18n_customizer.presets", "Presets loaded.", cancellationToken).ConfigureAwait(false);

    /// <summary>Previews a preset.</summary>
    /// <param name="presetCode">The preset.</param>
    /// <param name="locale">Only one locale.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The differences.</returns>
    [HttpGet(Preset + "/preview", Name = "api.v1.i18n.admin.presets.preview")]
    [ProducesResponseType<ApiResponse<IReadOnlyList<PresetPreviewRowDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Preview(string presetCode, [FromQuery] string? locale, CancellationToken cancellationToken) =>
        await AnswerAsync(await mediator.Send(new PreviewPresetQuery(presetCode, locale), cancellationToken).ConfigureAwait(false), "i18n_customizer.preset_preview", "Preview loaded.", cancellationToken).ConfigureAwait(false);

    /// <summary>Applies a preset.</summary>
    /// <param name="presetCode">The preset.</param>
    /// <param name="body">The options.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The outcome.</returns>
    [HttpPost(Preset + "/apply", Name = "api.v1.i18n.admin.presets.apply")]
    [ProducesResponseType<ApiResponse<PresetApplyDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> Apply(string presetCode, [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] ApplyPresetBody? body, CancellationToken cancellationToken) =>
        await AnswerAsync(await mediator.Send(new ApplyPresetCommand(presetCode, body?.OverwriteManualOverrides ?? false), cancellationToken).ConfigureAwait(false), "i18n_customizer.preset_applied", "Preset applied.", cancellationToken).ConfigureAwait(false);

    /// <summary>Rolls a preset back.</summary>
    /// <param name="presetCode">The preset.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The outcome.</returns>
    [HttpPost(Preset + "/rollback", Name = "api.v1.i18n.admin.presets.rollback")]
    [ProducesResponseType<ApiResponse<PresetRollbackDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> Rollback(string presetCode, CancellationToken cancellationToken) =>
        await AnswerAsync(await mediator.Send(new RollbackPresetCommand(presetCode), cancellationToken).ConfigureAwait(false), "i18n_customizer.preset_rolled_back", "Preset rolled back.", cancellationToken).ConfigureAwait(false);

    /// <summary>Exports company texts.</summary>
    /// <param name="format">"json", "csv" or "xliff".</param>
    /// <param name="locale">Only one locale.</param>
    /// <param name="module">Only one module.</param>
    /// <param name="scope">"overrides" or "all".</param>
    /// <param name="xliffVersion">"1.2" or "2.0".</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The file.</returns>
    [HttpGet("admin/export", Name = "api.v1.i18n.admin.export")]
    [ProducesResponseType<FileContentResult>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> Export(
        [FromQuery] string? format,
        [FromQuery] string? locale,
        [FromQuery] string? module,
        [FromQuery] string? scope,
        [FromQuery(Name = "xliff_version")] string? xliffVersion,
        CancellationToken cancellationToken) =>
        ExportAsync(new ExportOverridesQuery(format, locale, module, scope, xliffVersion), cancellationToken);

    /// <summary>Alias of the export.</summary>
    /// <param name="format">"json", "csv" or "xliff".</param>
    /// <param name="locale">Only one locale.</param>
    /// <param name="module">Only one module.</param>
    /// <param name="scope">"overrides" or "all".</param>
    /// <param name="xliffVersion">"1.2" or "2.0".</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The file.</returns>
    [HttpGet("overrides/export", Name = "api.v1.i18n.overrides.export")]
    [ProducesResponseType<FileContentResult>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> ExportAlias(
        [FromQuery] string? format,
        [FromQuery] string? locale,
        [FromQuery] string? module,
        [FromQuery] string? scope,
        [FromQuery(Name = "xliff_version")] string? xliffVersion,
        CancellationToken cancellationToken) =>
        ExportAsync(new ExportOverridesQuery(format, locale, module, scope, xliffVersion), cancellationToken);

    /// <summary>Imports company texts; a dry run unless "dry_run" is false.</summary>
    /// <param name="file">The file.</param>
    /// <param name="format">The format.</param>
    /// <param name="dryRun">Preview only, the default.</param>
    /// <param name="acknowledge">Accepts changing fiscal labels.</param>
    /// <param name="strict">Refuses the whole file when a row is refused.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The report.</returns>
    [HttpPost("admin/import", Name = "api.v1.i18n.admin.import")]
    [EnableRateLimiting(Hosting.RateLimitingSettings.SensitiveSystemPolicy)]
    [Consumes("multipart/form-data")]
    [ProducesResponseType<ApiResponse<OverrideImportDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public Task<IActionResult> Import(
        IFormFile? file,
        [FromForm] string? format,
        [FromForm(Name = "dry_run")] string? dryRun,
        [FromForm(Name = "acknowledge_fiscal_warning")] string? acknowledge,
        [FromForm] string? strict,
        CancellationToken cancellationToken) =>
        ImportAsync(file, format, dryRun, acknowledge, strict, cancellationToken);

    /// <summary>Alias of the import.</summary>
    /// <param name="file">The file.</param>
    /// <param name="format">The format.</param>
    /// <param name="dryRun">Preview only, the default.</param>
    /// <param name="acknowledge">Accepts changing fiscal labels.</param>
    /// <param name="strict">Refuses the whole file when a row is refused.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The report.</returns>
    [HttpPost("overrides/import", Name = "api.v1.i18n.overrides.import")]
    [EnableRateLimiting(Hosting.RateLimitingSettings.SensitiveSystemPolicy)]
    [Consumes("multipart/form-data")]
    [ProducesResponseType<ApiResponse<OverrideImportDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public Task<IActionResult> ImportAlias(
        IFormFile? file,
        [FromForm] string? format,
        [FromForm(Name = "dry_run")] string? dryRun,
        [FromForm(Name = "acknowledge_fiscal_warning")] string? acknowledge,
        [FromForm] string? strict,
        CancellationToken cancellationToken) =>
        ImportAsync(file, format, dryRun, acknowledge, strict, cancellationToken);

    private static bool Flag(string? value, bool fallback) =>
        string.IsNullOrEmpty(value) ? fallback : string.Equals(value, "1", StringComparison.Ordinal) || string.Equals(value, "true", StringComparison.OrdinalIgnoreCase);

    private async Task<IActionResult> EntriesAsync(DictionaryEntriesRequest request, CancellationToken cancellationToken)
    {
        var query = new ListDictionaryEntriesQuery(
            request.Search,
            request.Key,
            request.ModuleScope,
            request.Locale,
            Flag(request.OverriddenOnly, fallback: false),
            Flag(request.FiscalProtected, fallback: false),
            request.Page ?? 1,
            request.PerPage ?? 50);
        return await AnswerAsync(await mediator.Send(query, cancellationToken).ConfigureAwait(false), "i18n_customizer.entries", "Entries loaded.", cancellationToken).ConfigureAwait(false);
    }

    private async Task<IActionResult> ExportAsync(ExportOverridesQuery query, CancellationToken cancellationToken)
    {
        var file = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        Response.Headers.CacheControl = "private, no-store";
        return File(file.Content.ToArray(), file.ContentType, file.FileName);
    }

    private async Task<IActionResult> ImportAsync(IFormFile? file, string? format, string? dryRun, string? acknowledge, string? strict, CancellationToken cancellationToken)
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

        var command = new ImportOverridesCommand(file?.FileName, content, format, Flag(dryRun, fallback: true), Flag(acknowledge, fallback: false), Flag(strict, fallback: false));
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return result.DryRun
            ? await AnswerAsync(result, "i18n_customizer.import_preview", "Import checked.", cancellationToken).ConfigureAwait(false)
            : await AnswerAsync(result, "i18n_customizer.import_committed", "Import applied.", cancellationToken).ConfigureAwait(false);
    }

    private async Task<IActionResult> AnswerAsync<T>(T data, string key, string fallback, CancellationToken cancellationToken)
    {
        var message = await messages.TranslateAsync(key, fallback, cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(data, message));
    }
}
