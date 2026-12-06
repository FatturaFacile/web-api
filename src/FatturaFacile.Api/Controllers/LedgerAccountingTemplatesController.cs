// <copyright file="LedgerAccountingTemplatesController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Ledger;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Ledger.AccountingTemplates;
using FatturaFacile.Application.Ledger.Journals;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The accounting templates, the parametric journal templates called "causali contabili" (Laravel "AccountingTemplateController",
/// module "ledger"): the system templates and the ones of the tenant, a preview of the lines a template yields and its posting to
/// the journal. Reading needs the read level of the module, every other call the write level.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route(GeneralLedgerModule.Route + "/accounting-templates")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class LedgerAccountingTemplatesController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>
    /// Lists the active templates by code: the system templates and the ones of the tenant, with the name in the request locale.
    /// </summary>
    /// <param name="category">The category filter.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The templates; the list is not paged.</returns>
    [HttpGet(Name = "general-ledger.accounting-templates.index")]
    [ModuleAccess(GeneralLedgerModule.Code)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<AccountingTemplateDto>>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Index([FromQuery(Name = "category")] string? category, CancellationToken cancellationToken)
    {
        var templates = await mediator.Send(new ListAccountingTemplatesQuery(RequestLocale.Current().Value, category), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("general_ledger.messages.accounting_templates_retrieved", "Accounting templates retrieved successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(templates, message));
    }

    /// <summary>
    /// Creates a template of the tenant. Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="body">The template fields.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The created template.</returns>
    [HttpPost(Name = "general-ledger.accounting-templates.store")]
    [ModuleAccess(GeneralLedgerModule.Code, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<AccountingTemplateDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Store([FromBody] JsonElement body, [FromServices] IValidator<SaveAccountingTemplateCommand> validator, CancellationToken cancellationToken)
    {
        var command = await AccountingTemplatePayload.Parse(body, RequestLocale.Current().Value).EnsureTypesAsync(id: null, validator, cancellationToken).ConfigureAwait(false);
        var template = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("general_ledger.messages.accounting_template_created", "Accounting template created successfully", cancellationToken).ConfigureAwait(false);
        return CreatedAtRoute("general-ledger.accounting-templates.show", new { id = template.Id, version = "1" }, ApiResponse.Created(template, message));
    }

    /// <summary>
    /// Gets a template, active or not.
    /// </summary>
    /// <param name="id">The template identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The template.</returns>
    [HttpGet("{id:guid}", Name = "general-ledger.accounting-templates.show")]
    [ModuleAccess(GeneralLedgerModule.Code)]
    [ProducesResponseType<ApiResponse<AccountingTemplateDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken)
    {
        var template = await mediator.Send(new GetAccountingTemplateQuery(id, RequestLocale.Current().Value), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("general_ledger.messages.accounting_template_retrieved", "Accounting template retrieved successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(template, message));
    }

    /// <summary>
    /// Changes a template of the tenant: only the fields that are sent are replaced; a system template is refused (403).
    /// </summary>
    /// <param name="id">The template identifier.</param>
    /// <param name="body">The template fields.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The changed template.</returns>
    [HttpPut("{id:guid}", Name = "general-ledger.accounting-templates.update")]
    [ModuleAccess(GeneralLedgerModule.Code, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<AccountingTemplateDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Update(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<SaveAccountingTemplateCommand> validator, CancellationToken cancellationToken)
    {
        var command = await AccountingTemplatePayload.Parse(body, RequestLocale.Current().Value).EnsureTypesAsync(id, validator, cancellationToken).ConfigureAwait(false);
        var template = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("general_ledger.messages.accounting_template_updated", "Accounting template updated successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(template, message));
    }

    /// <summary>
    /// Deletes a template of the tenant; a system template is refused (403).
    /// </summary>
    /// <param name="id">The template identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>An envelope without data.</returns>
    [HttpDelete("{id:guid}", Name = "general-ledger.accounting-templates.destroy")]
    [ModuleAccess(GeneralLedgerModule.Code, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<object>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Destroy(Guid id, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new DeleteAccountingTemplateCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("general_ledger.messages.accounting_template_deleted", "Accounting template deleted successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success<object>(data: null, message));
    }

    /// <summary>
    /// Previews the lines a template yields for an amount, a tax rate and the accounts bound to its parameters; nothing is written.
    /// </summary>
    /// <param name="id">The template identifier.</param>
    /// <param name="body">The inputs of the user.</param>
    /// <param name="validator">The query validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The lines and their totals.</returns>
    [HttpPost("{id:guid}/preview", Name = "general-ledger.accounting-templates.preview")]
    [ModuleAccess(GeneralLedgerModule.Code, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<AccountingTemplatePreviewDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Preview(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<PreviewAccountingTemplateQuery> validator, CancellationToken cancellationToken)
    {
        var query = await AccountingTemplateRunPayload.ForPreview(body).ToPreviewAsync(id, validator, cancellationToken).ConfigureAwait(false);
        var preview = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("general_ledger.messages.accounting_template_previewed", "Accounting template previewed successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(preview, message));
    }

    /// <summary>
    /// Posts a template to the journal with the inputs of the user. Lines that do not balance are refused with 422;
    /// the journal goes through the posting rules of the journal (period, lock, four-eyes approval).
    /// </summary>
    /// <param name="id">The template identifier.</param>
    /// <param name="body">The inputs of the user and the journal fields.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The journal that was created.</returns>
    [HttpPost("{id:guid}/post", Name = "general-ledger.accounting-templates.post")]
    [ModuleAccess(GeneralLedgerModule.Code, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<JournalDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Post(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<PostAccountingTemplateCommand> validator, CancellationToken cancellationToken)
    {
        var command = await AccountingTemplateRunPayload.ForPosting(body).ToPostAsync(id, RequestLocale.Current().Value, validator, cancellationToken).ConfigureAwait(false);
        var journal = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("general_ledger.messages.accounting_template_posted", "Accounting template posted successfully", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(journal, message));
    }
}
