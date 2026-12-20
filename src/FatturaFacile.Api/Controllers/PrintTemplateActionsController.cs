// <copyright file="PrintTemplateActionsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.PrintDesigner;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.PrintDesigner;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The actions on one print template: the render preview in PDF, ZPL or ESC/POS and the choice of the default template of a document type, module
/// "print_designer". Send an "Idempotency-Key" header to make the retries of a write safe.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/print-templates")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class PrintTemplateActionsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>
    /// Renders a template, with the unsaved changes of the designer in "draft", with the sample document or the stored document "document_id", in the
    /// "language" (it, de, fr, en) and the "format" (pdf, zpl, escpos). Nothing is stored.
    /// </summary>
    /// <param name="id">The template, also a system template.</param>
    /// <param name="body">The request body, which may be empty.</param>
    /// <param name="validator">The query validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The rendered document: binary formats are base 64 encoded.</returns>
    [HttpPost("{id:guid}/preview", Name = "print-templates.preview")]
    [ModuleAccess(PrintTemplatesController.Module)]
    [ProducesResponseType<ApiResponse<PrintPreviewDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Preview(Guid id, [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] JsonElement? body, [FromServices] IValidator<PreviewPrintTemplateQuery> validator, CancellationToken cancellationToken)
    {
        var query = await PrintDesignerPayload.PreviewAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("printDesigner.message.previewed", "Preview rendered.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Makes a template of the company the default of its document type; the other defaults of the type are cleared.</summary>
    /// <param name="id">The template.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The template with its new default state.</returns>
    [HttpPost("{id:guid}/set-default", Name = "print-templates.set-default")]
    [ModuleAccess(PrintTemplatesController.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<PrintTemplateDetailDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> SetDefault(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new SetDefaultPrintTemplateCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("printDesigner.message.defaultSet", "The template is now the default of its document type.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }
}
