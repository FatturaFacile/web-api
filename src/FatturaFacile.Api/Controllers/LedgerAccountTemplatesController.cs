// <copyright file="LedgerAccountTemplatesController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Ledger;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Ledger.Templates;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The chart of accounts templates (Laravel "AccountTemplateController", module "ledger"): the list and the import into the chart
/// of accounts of the active company.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route(GeneralLedgerModule.Route + "/account-templates")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class LedgerAccountTemplatesController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>
    /// Lists the available templates; the localized UI copy is returned in "meta".
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The templates.</returns>
    [HttpGet(Name = "general-ledger.account-templates.index")]
    [ModuleAccess(GeneralLedgerModule.Code)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<ChartTemplateSummaryDto>>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var list = await mediator.Send(new ListChartTemplatesQuery(RequestLocale.Current()), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("general_ledger.messages.templates_retrieved", "Chart templates retrieved successfully", cancellationToken).ConfigureAwait(false);
        var meta = new Dictionary<string, object?>(StringComparer.Ordinal) { ["ui_copy"] = list.UiCopy };
        return Ok(ApiResponse.Success(list.Templates, message, meta));
    }

    /// <summary>
    /// Imports a template into the chart of accounts, skipping the account codes that exist ("include_default_mappings" and
    /// "locale" in the optional body). Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="template">The template key.</param>
    /// <param name="body">The optional body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The import summary.</returns>
    [HttpPost("{template}/import", Name = "general-ledger.account-templates.import")]
    [ModuleAccess(GeneralLedgerModule.Code, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ChartTemplateImportDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Import(
        string template,
        [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] JsonElement? body,
        [FromServices] IValidator<ImportChartTemplateCommand> validator,
        CancellationToken cancellationToken)
    {
        var language = RequestLocale.Current().Language;
        var command = await ChartTemplateImportPayload.Parse(JsonBody.OrEmpty(body)).EnsureTypesAsync(template, language, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("general_ledger.messages.template_imported", "Chart template imported successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }
}
