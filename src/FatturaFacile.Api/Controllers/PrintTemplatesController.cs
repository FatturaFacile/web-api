// <copyright file="PrintTemplatesController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.PrintDesigner;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.PrintDesigner;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The print templates of the company and the system templates, module "print_designer": list, detail, save with layout and compliance
/// validation, copy and delete. Send an "Idempotency-Key" header to make the retries of a write safe.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/print-templates")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class PrintTemplatesController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>The module of the print designer.</summary>
    public const string Module = "print_designer";

    /// <summary>Lists the templates, the default first and then by name: query "document_type", "page_size", "search", "page" and "per_page".</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A page of templates, or the distinct values of a column.</returns>
    [HttpGet(Name = "print-templates.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<PrintTemplateSummaryDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListPrintTemplatesQuery(PrintDesignerPayload.Filter(Request.Query), GridRequestReader.Read(Request.Query)), cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("printDesigner.message.listed", "Data loaded.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    /// <summary>Creates a template after the layout and compliance validation.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The saved template.</returns>
    [HttpPost(Name = "print-templates.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<PrintTemplateDetailDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Store([FromBody] JsonElement body, [FromServices] IValidator<SavePrintTemplateCommand> validator, CancellationToken cancellationToken)
    {
        var command = await PrintDesignerPayload.SaveAsync(id: null, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("printDesigner.message.templateSaved", "Template saved.", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result, message));
    }

    /// <summary>Gets the tree of the data-binding fields of a document type: query "document_type".</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The categories of fields.</returns>
    [HttpGet("binding-fields", Name = "print-templates.binding-fields")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<PrintBindingCategoryDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> BindingFields(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListPrintBindingFieldsQuery(PrintDesignerPayload.Filter(Request.Query)), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("printDesigner.message.listed", "Data loaded.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Lists the documents of a type that can be picked for a preview: query "document_type" and "search".</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The documents; none without a document type.</returns>
    [HttpGet("documents/lookup", Name = "print-templates.documents.lookup")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<PrintDocumentLookupItemDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> DocumentsLookup(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new LookupPrintDocumentsQuery(PrintDesignerPayload.Filter(Request.Query)), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("printDesigner.message.listed", "Data loaded.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Validates a draft layout without storing it.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The query validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The violations, the warnings and the compliance badges.</returns>
    [HttpPost("validate", Name = "print-templates.validate")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<PrintTemplateValidationDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> ValidateDraft([FromBody] JsonElement body, [FromServices] IValidator<ValidatePrintTemplateQuery> validator, CancellationToken cancellationToken)
    {
        var query = await PrintDesignerPayload.ValidateAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        var key = result.Valid ? "printDesigner.message.layoutValid" : "printDesigner.message.layoutInvalid";
        var message = await messages.TranslateAsync(key, result.Valid ? "The layout is valid." : "The layout breaks one or more rules.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Gets a template with its protected zones, its version history and the binding fields of its document type.</summary>
    /// <param name="id">The template.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The saved template.</returns>
    [HttpGet("{id:guid}", Name = "print-templates.show")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<PrintTemplateDetailDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetPrintTemplateQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("printDesigner.message.shown", "Template loaded.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Saves a template as a new version; a system template is read-only.</summary>
    /// <param name="id">The template.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The saved template.</returns>
    [HttpPut("{id:guid}", Name = "print-templates.update")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<PrintTemplateDetailDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Update(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<SavePrintTemplateCommand> validator, CancellationToken cancellationToken)
    {
        var command = await PrintDesignerPayload.SaveAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("printDesigner.message.templateSaved", "Template saved.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Deletes a template of the company; a system template cannot be deleted.</summary>
    /// <param name="id">The template.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpDelete("{id:guid}", Name = "print-templates.destroy")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<object>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Destroy(Guid id, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new DeletePrintTemplateCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("printDesigner.message.templateDeleted", "Template deleted.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success<object>(data: null, message));
    }

    /// <summary>Copies a template, also a system template, into the company.</summary>
    /// <param name="id">The template to copy.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The copy.</returns>
    [HttpPost("{id:guid}/duplicate", Name = "print-templates.duplicate")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<PrintTemplateDetailDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Duplicate(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new DuplicatePrintTemplateCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("printDesigner.message.templateSaved", "Template saved.", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result, message));
    }
}
