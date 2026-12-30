// <copyright file="LocalizationController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Api.TransferPricing;
using FatturaFacile.Application.LocalizationAdmin;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>Interface and document languages of the user and of the company.</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}")]
[Produces("application/json")]
[Authorize]
[RequireTenantContext]
public sealed class LocalizationController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Resources = "{resource:regex(^(products|product-categories|payment-terms|units-of-measure)$)}/{id:guid}/translations";
    private const string Documents = "documents/{type:regex(^(invoice|quote|delivery_note|payment_reminder|purchase_order)$)}/{id:guid}/locale";

    /// <summary>Stores the interface language of the signed-in user.</summary>
    /// <param name="command">The body.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The language.</returns>
    [HttpPut("profile/locale", Name = "api.v1.profile.locale")]
    [ProducesResponseType<ApiResponse<ProfileLocaleDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> UpdateProfileLocale(UpdateProfileLocaleCommand command, CancellationToken cancellationToken) =>
        await AnswerAsync(await mediator.Send(command, cancellationToken).ConfigureAwait(false), "localization.profile_saved", "Language saved.", cancellationToken).ConfigureAwait(false);

    /// <summary>Gets the localization settings of the company.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The settings.</returns>
    [HttpGet("settings/localization", Name = "api.v1.localization.settings.show")]
    [ProducesResponseType<ApiResponse<LocaleSettingsDto>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Settings(CancellationToken cancellationToken) =>
        await AnswerAsync(await mediator.Send(new GetLocaleSettingsQuery(), cancellationToken).ConfigureAwait(false), "localization.settings", "Localization settings loaded.", cancellationToken).ConfigureAwait(false);

    /// <summary>Changes the localization settings of the company.</summary>
    /// <param name="command">The body.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The settings.</returns>
    [HttpPut("settings/localization", Name = "api.v1.localization.settings.update")]
    [ProducesResponseType<ApiResponse<LocaleSettingsDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> UpdateSettings(UpdateLocaleSettingsCommand command, CancellationToken cancellationToken) =>
        await AnswerAsync(await mediator.Send(command, cancellationToken).ConfigureAwait(false), "localization.settings_saved", "Localization settings saved.", cancellationToken).ConfigureAwait(false);

    /// <summary>Gets the print language of a document.</summary>
    /// <param name="type">The document type.</param>
    /// <param name="id">The document.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The language.</returns>
    [HttpGet(Documents, Name = "api.v1.localization.documents.locale.show")]
    [ProducesResponseType<ApiResponse<DocumentLocaleDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DocumentLocale(string type, Guid id, CancellationToken cancellationToken) =>
        await AnswerAsync(await mediator.Send(new GetDocumentLocaleQuery(type, id), cancellationToken).ConfigureAwait(false), "localization.document_locale", "Document language loaded.", cancellationToken).ConfigureAwait(false);

    /// <summary>Changes the print language of a draft document.</summary>
    /// <param name="type">The document type.</param>
    /// <param name="id">The document.</param>
    /// <param name="body">The body.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The language.</returns>
    [HttpPut(Documents, Name = "api.v1.localization.documents.locale.update")]
    [ProducesResponseType<ApiResponse<DocumentLocaleDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> UpdateDocumentLocale(string type, Guid id, ProfileLocaleDto body, CancellationToken cancellationToken) =>
        await AnswerAsync(await mediator.Send(new UpdateDocumentLocaleCommand(type, id, body?.Locale), cancellationToken).ConfigureAwait(false), "localization.document_locale_saved", "Document language saved.", cancellationToken).ConfigureAwait(false);

    /// <summary>Downloads the Italian translation of an issued invoice.</summary>
    /// <param name="id">The invoice.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The PDF.</returns>
    [HttpGet("sales/invoices/{id:guid}/italian-translation-print", Name = "api.v1.localization.invoices.italian-translation-print")]
    [ModuleAccess("invoicing", ModuleAccessLevel.Read)]
    [ProducesResponseType<FileContentResult>(StatusCodes.Status200OK, "application/pdf")]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> ItalianTranslation(Guid id, CancellationToken cancellationToken)
    {
        var file = await mediator.Send(new PrintItalianTranslationQuery(id), cancellationToken).ConfigureAwait(false);
        return File(file.Content.ToArray(), file.ContentType, file.FileName);
    }

    /// <summary>Gets the translations of a master data record.</summary>
    /// <param name="resource">The resource.</param>
    /// <param name="id">The record.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The translations.</returns>
    [HttpGet(Resources, Name = "api.v1.localization.resources.translations.show")]
    [ProducesResponseType<ApiResponse<RecordTranslationsDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> RecordTranslations(string resource, Guid id, CancellationToken cancellationToken) =>
        await AnswerAsync(await mediator.Send(new GetRecordTranslationsQuery(resource, id), cancellationToken).ConfigureAwait(false), "localization.record_translations", "Translations loaded.", cancellationToken).ConfigureAwait(false);

    /// <summary>Sets the translations of a master data record.</summary>
    /// <param name="resource">The resource.</param>
    /// <param name="id">The record.</param>
    /// <param name="body">The body.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The translations.</returns>
    [HttpPut(Resources, Name = "api.v1.localization.resources.translations.update")]
    [ProducesResponseType<ApiResponse<RecordTranslationsDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> SaveRecordTranslations(string resource, Guid id, RecordTranslationsBody body, CancellationToken cancellationToken) =>
        await AnswerAsync(await mediator.Send(new SaveRecordTranslationsCommand(resource, id, body?.Translations), cancellationToken).ConfigureAwait(false), "localization.record_translations_saved", "Translations saved.", cancellationToken).ConfigureAwait(false);

    private async Task<IActionResult> AnswerAsync<T>(T data, string key, string fallback, CancellationToken cancellationToken)
    {
        var message = await messages.TranslateAsync(key, fallback, cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(data, message));
    }
}
