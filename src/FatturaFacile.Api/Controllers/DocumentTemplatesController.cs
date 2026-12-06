// <copyright file="DocumentTemplatesController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Settings;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Responses;
using FatturaFacile.Application.Settings.DocumentTemplates;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// PDF branding of the tenant per document type (Laravel "DocumentTemplateController", module "integrations").
/// </summary>
/// <param name="mediator">The mediator.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/settings/document-templates")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class DocumentTemplatesController(ISender mediator) : ControllerBase
{
    /// <summary>
    /// The module guarding the templates.
    /// </summary>
    public const string Module = "integrations";

    /// <summary>
    /// Lists the templates ordered by document type.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The templates.</returns>
    [HttpGet(Name = "settings.document-templates.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<DocumentTemplateDto>>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var templates = await mediator.Send(new ListDocumentTemplatesQuery(), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(templates, "Document templates retrieved"));
    }

    /// <summary>
    /// Creates or updates the template of a document type; only the supplied fields change.
    /// </summary>
    /// <param name="type">The document type.</param>
    /// <param name="body">The fields to change.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The saved template.</returns>
    [HttpPut("{type}", Name = "settings.document-templates.update")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<DocumentTemplateDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Update(
        string type,
        [FromBody] JsonElement body,
        [FromServices] IValidator<SaveDocumentTemplateCommand> validator,
        CancellationToken cancellationToken)
    {
        var payload = DocumentTemplatePayload.Parse(body);
        var template = await mediator.Send(payload.EnsureTypes(payload.ToCommand(type), validator), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(template, "Document template saved"));
    }

    /// <summary>
    /// Removes the template of a document type.
    /// </summary>
    /// <param name="type">The document type.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>An envelope without data.</returns>
    [HttpDelete("{type}", Name = "settings.document-templates.destroy")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<object>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Destroy(string type, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new DeleteDocumentTemplateCommand(type), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success<object>(data: null, "Document template removed"));
    }
}
